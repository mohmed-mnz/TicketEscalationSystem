using ApiDtos;
using ApiDtos.Ticket;
using DataModels.Models;
using System.Security.Claims;

namespace ServicesLayer.Interfaces;

public interface ITicketService
{
    Task<GResponse<TicketDto>>AddTicketAsync(TicketAddDto ticket);
    Task<GResponse< List<TicketDto>>> GetAllTicketsAsync();
    Task<GResponse<List<TicketDto>>> FilterTicketsAsync(string? status, string? department);
    Task<GResponse< List<TicketDto>>> GetAllTicketsAsyncPending();
    Task<GResponse<TicketDto?>> GetTicketByIdAsync(int id);
    Task HandleAutoEscalationAsync();
    Task<GResponse<List <TicketDto>>>UpdateTicket(List <TicketDto> ticket);
    Task<GResponse<List<TicketDto>>> GetTicketsForUserAsync(ClaimsPrincipal user, string? status, string? department);

}
