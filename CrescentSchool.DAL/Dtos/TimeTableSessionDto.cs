using CrescentSchool.Models.Enums;

namespace CrescentSchool.DAL.Dtos;

public class TimeTableSessionDto
{
    public DateTime SessionDateTime { get; set; }
    public string ZoomMeeting { get; set; } = string.Empty;
    public string StudentName { get; set; } = string.Empty;
    public string InstructorName { get; set; } = string.Empty;
    public long ZoomMeetingId { get; set; }
    public string Uuid { get; set; } = string.Empty;
    public Guid StudentId { get; set; }
    public Guid InstructorId { get; set; }
    public StudentAttendanceStatus? Canceled { get; set; }
    public SessionDuration Duration { get; set; }
    public bool IsPendingReschedule { get; set; } = false;
    public bool IsCompentasion { get; set; }
}
