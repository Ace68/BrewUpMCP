namespace SpiedoBresciano.Macelleria.Domain.Planning;

public interface ISpiedoPlanner
{
    Plan CreatePlan(PlanRequest request);
}

public record PlanRequest(
    int SkewerCount,
    int PiecesPerSkewer,
    DateTimeOffset? DesiredServeTime,
    TimeSpan? DesiredDuration
);

public class SpiedoPlanner : ISpiedoPlanner
{
    private static readonly MeatKind[] DefaultSequence =
    [
        MeatKind.Potato, // potato at the beginning touching the metal
        MeatKind.PorkRib,
        MeatKind.Chicken,
        MeatKind.PorkLoinRoll,
        MeatKind.Rabbit,
        MeatKind.GameBird,
        MeatKind.Potato // potato at the end touching the metal
    ];

    public Plan CreatePlan(PlanRequest request)
    {
        if (request.SkewerCount <= 0) throw new ArgumentOutOfRangeException(nameof(request.SkewerCount));
        if (request.PiecesPerSkewer <= 0) throw new ArgumentOutOfRangeException(nameof(request.PiecesPerSkewer));

        // Duration per spec: 4-6h typical, 6h classic
        var duration = request.DesiredDuration ?? TimeSpan.FromHours(6);

        // Serve time drives cook start
        var cookStart = (request.DesiredServeTime ?? DateTimeOffset.Now.Add(duration)) - duration;

        // Build layout
        var layout = BuildLayout(request.SkewerCount, request.PiecesPerSkewer);

        // Timeline of actions per spec
        var timeline = BuildTimeline(duration);

        return new Plan(cookStart, duration, request.SkewerCount, layout, timeline);
    }

    private static List<Skewer> BuildLayout(int skewers, int piecesPerSkewer)
    {
        var list = new List<Skewer>(skewers);
        for (var i = 0; i < skewers; i++)
        {
            var skewer = new Skewer(i + 1);

            // enforce: alternate meats; insert Sage between meats
            var sequence = BuildSequence(piecesPerSkewer);
            foreach (var kind in sequence)
            {
                if (kind == MeatKind.SageLeaf)
                {
                    skewer.Add(new Piece(MeatKind.SageLeaf, 1));
                }
                else
                {
                    skewer.Add(new Piece(kind, 75)); // 70-80g per piece
                }
            }

            list.Add(skewer);
        }
        return list;
    }

    private static IEnumerable<MeatKind> BuildSequence(int piecesPerSkewer)
    {
        // Always ensure potatoes at both ends
        // Core sequence follows: costoletta (PorkRib), pollo (Chicken), lonza (PorkLoinRoll), coniglio (Rabbit), uccello (GameBird)
        var core = DefaultSequence;

        var seq = new List<MeatKind>();
        // We'll construct until we reach requested pieces
        while (seq.Count < piecesPerSkewer)
        {
            foreach (var kind in core)
            {
                if (seq.Count == 0)
                {
                    seq.Add(kind);
                }
                else
                {
                    // add sage leaf between pieces when previous and next are meat (not potato)
                    var prev = seq[^1];
                    if (prev != MeatKind.Potato && kind != MeatKind.Potato)
                        seq.Add(MeatKind.SageLeaf);
                    seq.Add(kind);
                }

                if (seq.Count >= piecesPerSkewer) break;
            }
        }

        // Trim to exact lenght, but keep potatoes at ends if possible
        if (seq.Count > piecesPerSkewer)
            seq = seq.Take(piecesPerSkewer).ToList();

        // Ensure first and last are potato when pieces allow
        if (seq.Count >= 2)
        {
            seq[0] = MeatKind.Potato;
            seq[^1] = MeatKind.Potato;
        }

        return seq;
    }

    private static List<TimedAction> BuildTimeline(TimeSpan duration)
    {
        var actions = new List<TimedAction>
        {
            new(TimeSpan.Zero, "Start dry cook", "Begin with embers 15-20cm from meat, constant rotation"),
            new(TimeSpan.FromMinutes(30), "Start butter basting", "Melt butter from above and baste every 45 minutes"),
            new(TimeSpan.FromHours(1), "Salt generously", "Single abundant salting; or multiple lighter saltings by taste"),
        };

        // Add butter intervals every 45 minutes after 30m until last 15m
        var t = TimeSpan.FromMinutes(30 + 45); // first repeat after 75m
        while (t < duration - TimeSpan.FromMinutes(15))
        {
            actions.Add(new TimedAction(t, "Butter basting", "Re-use collected butter from drip pan"));
            t += TimeSpan.FromMinutes(45);
        }

        actions.Add(new TimedAction(duration - TimeSpan.FromMinutes(15), "Add strong embers", "Stop buttering; crisp exterior and dry residual butter"));
        actions.Add(new TimedAction(duration, "Serve", "Meat brownish-red, shiny surface, crisp outside, soft inside. Keep hot; serve with polenta and the butter drippings (intingolo)."));
        return actions.OrderBy(a => a.Offset).ToList();
    }
}
