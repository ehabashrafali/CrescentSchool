using CrescentSchool.Models.Enums;

namespace CrescentSchool.DAL.Dtos;

public class CreateCompensationUpcomingSessionDto
{
    public Guid StudentId { get; set; }
    public Guid InstructorId { get; set; }
    public DateTimeOffset SessionDateTime { get; set; }
    public SessionDuration Duration { get; set; }
}
