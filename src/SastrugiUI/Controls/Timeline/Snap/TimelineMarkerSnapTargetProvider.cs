using SastrugiUI.Controls.Timeline.Model;

namespace SastrugiUI.Controls.Timeline.Snap;

/// <summary>Exposes marker times as magnetic snap targets.</summary>
public sealed class TimelineMarkerSnapTargetProvider : ITimelineSnapTargetProvider
{
    private readonly TimelineProject project;

    public TimelineMarkerSnapTargetProvider(TimelineProject project) => this.project = project;

    public IEnumerable<double> GetSnapTimes()
    {
        foreach (var marker in project.Markers)
            yield return marker.Time;
    }
}
