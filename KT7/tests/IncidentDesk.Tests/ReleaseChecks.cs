using IncidentDesk;

namespace IncidentDesk.Tests;

public class ReleaseChecks
{
    private readonly IncidentDeskService desk = new();
    private readonly User owner = new("ira", "media", Role.Reporter);
    private readonly User teammate = new("lev", "media", Role.Reporter);
    private readonly User lead = new("lead", "media", Role.Coordinator);
    private readonly User technician = new("tech", "media", Role.Responder);

    private Incident StartIncident()
    {
        var item = desk.Create(owner, "Шум в наушниках", Severity.Normal);
        desk.Assign(lead, item.Id, technician);
        return desk.Start(technician, item.Id);
    }

    [Fact]
    public void ReporterListShowsOnlyOwnRecord()
    {
        var own = desk.Create(owner, "Не работает левый канал", Severity.Normal);
        var other = desk.Create(teammate, "Сбой при записи", Severity.Normal);
        var outside = new User("yan", "office", Role.Reporter);
        var remote = desk.Create(outside, "Нет сигнала", Severity.Normal);
        var visible = desk.List(owner);

        Assert.Contains(visible, item => item.Id == own.Id);
        Assert.DoesNotContain(visible, item => item.Id == remote.Id);
        Assert.DoesNotContain(visible, item => item.Id == other.Id);
    }

    [Fact]
    public void AuditorCannotCloseActiveIncident()
    {
        var active = StartIncident();
        var auditor = new User("audit", "media", Role.Auditor);
        Assert.Throws<AccessDeniedException>(() => desk.Close(auditor, active.Id));
        Assert.Equal(active, desk.Get(owner, active.Id));
    }

    [Fact]
    public void ActiveIncidentRejectsOwnerRename()
    {
        var active = StartIncident();
        Assert.Throws<InvalidIncidentStateException>(
            () => desk.Rename(owner, active.Id, "Запасная гарнитура"));
        Assert.Equal(active, desk.Get(owner, active.Id));
    }

    [Fact]
    public void ReporterCannotGetTeammatesRecord()
    {
        var record = desk.Create(teammate, "Мигает индикатор", Severity.Critical);
        Assert.Throws<AccessDeniedException>(() => desk.Get(owner, record.Id));
    }
}
