using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.DTOs;
using TaskManager.Application.Services;
using TaskManager.Domain.Entities;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationService _notifications;
    private readonly IMapper _mapper;

    public NotificationsController(NotificationService notifications, IMapper mapper)
    {
        _notifications = notifications;
        _mapper = mapper;
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetByUser(Guid userId)
    {
        var notes = await _notifications.GetByUserIdAsync(userId);
        return Ok(_mapper.Map<IEnumerable<NotificationDto>>(notes));
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateNotificationDto dto)
    {
        var note = _mapper.Map<Notification>(dto);
        await _notifications.AddAsync(note);

        return Ok(_mapper.Map<NotificationDto>(note));
    }

    [HttpPost("{id}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        await _notifications.MarkAsReadAsync(id);
        return Ok();
    }
}
