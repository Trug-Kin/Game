using System;
using System.Linq;

namespace ConRoi.Investigation
{
    // Canonical RAM owner. DTO/serializer/schema stay unchanged; no Unity authoring or disk IO.
    // Current is the compatibility path for existing N1 commands, not an untrusted-code boundary.
    public sealed class InvestigationSessionState
    {
        public InvestigationSession Current { get; private set; } = new InvestigationSession();
        public int Generation { get; private set; }

        public InvestigationSession ReadSnapshot() => InvestigationSerializer.Clone(Current);

        public void RestoreSnapshot(InvestigationSession restored)
        {
            if (restored == null) throw new ArgumentNullException(nameof(restored));
            if (restored.version != 37 || restored.namespaceId != "conroi.preview.prototype37")
                throw new InvalidOperationException("Wrong RAM namespace");
            if (restored.dossier == null || restored.dossier.observations == null ||
                restored.dossier.claims == null || restored.dossier.notes == null)
                throw new InvalidOperationException("RAM dossier is incomplete");
            // Do not retain an input snapshot that another reader can subsequently mutate.
            var replacement = InvestigationSerializer.Clone(restored);
            Current = replacement;
            Generation++;
        }

        internal int SynchronizeSelected(ConRoi.Investigation.V36.R107.FullInvestigationRuntime runtime) =>
            ObservationSynchronization.SynchronizeSelected(runtime, Current);

        internal bool RecordComparison(string id, string provenance, string text)
        {
            var dossier = Current.dossier;
            if (dossier.finalized) return false;
            var existing = dossier.observations.FirstOrDefault(o => o.id == id);
            if (existing != null) return existing.kind == "observation" && existing.source == provenance;
            // Only validated T4/T5 binding commands call this; no new IDs or grading rules.
            dossier.observations.Add(new ObservationRecord { id = id, source = provenance, kind = "observation", text = text });
            return true;
        }
    }
}
