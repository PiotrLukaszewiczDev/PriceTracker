namespace PriceTracker.Domain
{
    public class PriceSnapshotEvaluator
    {
        public Verdict Evaluate(IEnumerable<PriceSnapshot> snapshots)
        {
            PriceSnapshot? snapshot = snapshots.LastOrDefault();
            if (snapshot == null)
            {
                return Verdict.InsufficientData;
            }
            var snapshotsBeforePromotion = snapshots.Reverse().SkipWhile(s => s.IsOnPromotion);

            if (snapshot.IsOnPromotion == true && snapshot.DeclaredLowestPrice == null)
            {
                return Verdict.Suspicious;
            }
            if (!snapshotsBeforePromotion.Any())
            {
                return Verdict.InsufficientData;
            }
            if (snapshotsBeforePromotion.Min(s => s.Price) < snapshot.DeclaredLowestPrice)
            {
                return Verdict.Suspicious;
            }
            if (!snapshots.SkipLast(1).Any())
            {
                return Verdict.InsufficientData;
            }
            if (snapshot.Price < snapshots.SkipLast(1).Min(s => s.Price) || snapshot.IsOnPromotion == false)
            {
                return Verdict.Fair;
            }
            else
            {
                return Verdict.Suspicious;
            }

        }
    }
}
