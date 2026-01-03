using AutoMapper;
using TaskManager.API.DTOs;
using TaskManager.Domain.Entities;


namespace TaskManager.API.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // User
        CreateMap<User, UserDto>();
        CreateMap<User, CreateUserDto >();
        CreateMap<User, UpdateUserDto>();

        // Team
        CreateMap<Team, TeamDto>();
        CreateMap<Team, CreateTeamDto>();
        CreateMap<Team, UpdateTeamDto>();

        // Project
        CreateMap<Project, ProjectDto>();
        CreateMap<CreateProjectDto, Project>();
        CreateMap<UpdateProjectDto, Project>();

        // Task
        CreateMap<Task_, TaskDto>();
        CreateMap<Task_, CreateTaskDto>();
        CreateMap<Task_, UpdateTaskDto>();

        // Comment
        CreateMap<Comment, CommentDto>();
        CreateMap<Comment,CreateCommentDto>();

        // TaskHistory
        CreateMap<TaskHistory, TaskHistoryDto>();

        // Notification
        CreateMap<Notification, NotificationDto>();
        CreateMap<Notification,CreateNotificationDto>();
    }
}
