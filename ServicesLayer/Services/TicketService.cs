using ApiDtos;
using ApiDtos.Escalation;
using ApiDtos.Ticket;
using AutoMapper;
using DataLayer.Interfaces;
using DataModels.Enums;
using DataModels.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using ServicesLayer.HubConfig;
using ServicesLayer.Interfaces;
using System.Security.Claims;

namespace ServicesLayer.Services;

public class TicketService(ITicketRepository _repository, IMapper _mapper, IHubContext<TicketHub> _hubContext,ISettingsService _settingsService) : ITicketService
{
    public async Task<GResponse<TicketDto>> AddTicketAsync(TicketAddDto ticket)
    {
        var ticketModel = _mapper.Map<Ticket>(ticket);
        await _repository.AddTicket(ticketModel);
        var addedTicketDto = _mapper.Map<TicketDto>(ticketModel);
        await _hubContext.Clients.All.SendAsync("TicketAdded", addedTicketDto);
        return GResponse<TicketDto>.CreateSuccess(_mapper.Map<TicketDto>(ticketModel));
    }

    public async Task<GResponse<List<TicketDto>>> GetAllTicketsAsync()
    {
        var tickets = await _repository.GetAllTickets();
        return GResponse<List<TicketDto>>.CreateSuccess(_mapper.Map<List<TicketDto>>(tickets));
    }

    public async Task<GResponse<List<TicketDto>>> GetAllTicketsAsyncPending()
    {
        var tickets = await _repository.GetAllTicketsPending();
        return GResponse<List<TicketDto>>.CreateSuccess(_mapper.Map<List<TicketDto>>(tickets));
    }

    public async Task<GResponse<TicketDto?>> GetTicketByIdAsync(int id)
    {
        var ticket = await _repository.GetTicketById(id);
        if (ticket == null)
            return GResponse<TicketDto?>.CreateFailure("400", "Ticket not found");
        return GResponse<TicketDto?>.CreateSuccess(_mapper.Map<TicketDto>(ticket));
    }
    public async Task HandleAutoEscalationAsync()
    {
        var result = await GetAllTicketsAsyncPending();
        if (!result.IsSucceeded || result.Data == null)
            return;
        var settings = await _settingsService.GetSettingsAsync();
        if (settings == null) return;
        var updatedTickets = Escalation(result, settings);
        if (updatedTickets.Any())
            await UpdateTicket(updatedTickets);
        if (updatedTickets.Any())
        {
            await UpdateTicket(updatedTickets); 
        }

    }

    private List<TicketDto> Escalation(GResponse<List<TicketDto>> result, EscalationSettingsDto settings)
    {
        var updatedTickets = new List<TicketDto>();

        foreach (var ticket in result.Data ?? throw new ApplicationException("something wrong"))
        {
            var minutes = (DateTime.Now - ticket.CreatedTime).TotalMinutes;
            var originalStatus = ticket.Status;
            var originalDept = ticket.AssignedDepartment;

            if (minutes > settings.AdminCloseMinutes && ticket.AssignedDepartment != DepartmentLevel.Admin)
            {
                ticket.Status = TicketStatus.Closed;
                ticket.AssignedDepartment = DepartmentLevel.Admin;
            }
            else if (minutes > settings.OperationsToAdminMinutes && ticket.AssignedDepartment == DepartmentLevel.Operations)
            {
                ticket.Status = TicketStatus.Escalated;
                ticket.AssignedDepartment = DepartmentLevel.Admin;
            }
            else if (minutes > settings.SupportToOperationsMinutes && ticket.AssignedDepartment == DepartmentLevel.Support)
            {
                ticket.Status = TicketStatus.Escalated;
                ticket.AssignedDepartment = DepartmentLevel.Operations;
            }

            if (ticket.Status != originalStatus || ticket.AssignedDepartment != originalDept)
            {
                ticket.LastUpdatedTime = DateTime.Now;
                updatedTickets.Add(ticket);
            }
        }

        return updatedTickets;
    }


    public async Task<GResponse<List<TicketDto>>> UpdateTicket(List<TicketDto> tickets)
    {
        try
        {
            var ids = tickets.Select(t => t.Id).ToList();
            var existingTickets = await _repository.GetAllByIdsAsync(ids);

            var updatedList = new List<TicketDto>();

            foreach (var dto in tickets)
            {
                var entity = existingTickets.FirstOrDefault(e => e.Id == dto.Id);
                if (entity == null) continue;
                bool departmentChanged = entity.AssignedDepartment != dto.AssignedDepartment;
                bool statusChanged = entity.Status != dto.Status;
                bool responded = dto.IsResponded && !entity.IsResponded;
                entity.Status = dto.Status;
                entity.AssignedDepartment = dto.AssignedDepartment;
                entity.LastUpdatedTime = dto.LastUpdatedTime;
                entity.IsResponded = dto.IsResponded;
                entity.ResponseNotes = dto.ResponseNotes;

                updatedList.Add(dto);
                await NotifyClients(_hubContext, dto, departmentChanged, statusChanged, responded);
            }
            await _repository.Commit();
            await _hubContext.Clients.All.SendAsync("TicketUpdated", updatedList);
            return GResponse<List<TicketDto>>.CreateSuccess(updatedList);
        }
        catch (Exception ex)
        {
            return GResponse<List<TicketDto>>.CreateFailure("500", "Update failed: " + ex.Message);
        }
    }

    private static async Task NotifyClients(IHubContext<TicketHub> _hubContext, TicketDto dto, bool departmentChanged, bool statusChanged, bool responded)
    {
        if (responded)
        {
            await _hubContext.Clients.All.SendAsync("TicketResponded", new
            {
                message = $"Ticket #{dto.Id} has been responded to.",
                ticket = dto
            });
        }

        if (departmentChanged)
        {
            await _hubContext.Clients.All.SendAsync("TicketDepartmentChanged", new
            {
                message = $"Ticket #{dto.Id} assigned to {dto.AssignedDepartment}.",
                ticket = dto
            });
        }

        if (statusChanged)
        {
            await _hubContext.Clients.All.SendAsync("TicketStatusChanged", new
            {
                message = $"Ticket #{dto.Id} status updated to {dto.Status}.",
                ticket = dto
            });
        }
    }

    public async Task<GResponse<List<TicketDto>>> FilterTicketsAsync(string? status, string? department)
    {
        var departmentFilter = department ?? string.Empty;
        var statusFilter = status ?? string.Empty;
        var tickets = await _repository.GetAllTicketsBasedOnFilter(departmentFilter, statusFilter);
        return GResponse<List<TicketDto>>.CreateSuccess(_mapper.Map<List<TicketDto>>(tickets));
    }

    public async Task<GResponse<List<TicketDto>>> GetTicketsForUserAsync(ClaimsPrincipal user, string? status, string? department)
    {
        var query = _repository.AsQueryable();
        var userRole = user.FindFirst(ClaimTypes.Role)?.Value;
        if (Enum.TryParse<DepartmentLevel>(userRole, out var userDepartmentEnum))
        {
            if (userRole != "Admin")
                query = query.Where(t => t.AssignedDepartment == userDepartmentEnum);
        }

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<TicketStatus>(status, out var ticketStatus))
            query = query.Where(t => t.Status == ticketStatus);
        

        if (!string.IsNullOrEmpty(department) && Enum.TryParse<DepartmentLevel>(department, out var departmentFilterEnum))
        {
            if (user.IsInRole("Admin"))
                query = query.Where(t => t.AssignedDepartment == departmentFilterEnum);
        }

        var tickets = await query.OrderByDescending(t => t.CreatedTime).ToListAsync();
        var ticketDtos = _mapper.Map<List<TicketDto>>(tickets);

        return GResponse<List<TicketDto>>.CreateSuccess(ticketDtos);
    }
}
