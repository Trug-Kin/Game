using System;
using System.Linq;
using ConRoi.Investigation.V36.R107;

namespace ConRoi.Investigation
{
    // Logic-only synchronization; the caller supplies an existing runtime and canonical session.
    // No scene lookup, Editor dependency, profile IO or new evidence IDs.
    public static class ObservationSynchronization
    {
        public static int SynchronizeSelected(FullInvestigationRuntime runtime, InvestigationSession session)
        {
            if (runtime == null) throw new ArgumentNullException(nameof(runtime));
            if (session == null) throw new ArgumentNullException(nameof(session));
            var dossier = session.dossier;
            if (dossier.finalized) return 0;
            int added = 0;
            foreach (var record in runtime.GetRecords().Where(r => r.viewed && r.id != "clip" && r.id != "phone"))
            {
                var options = runtime.GetObservationOptions(record.id);
                foreach (int index in record.observations)
                {
                    string id = record.id + ".obs." + index;
                    if (index < 0 || index >= options.Length || dossier.observations.Any(o => o.id == id)) continue;
                    dossier.observations.Add(new ObservationRecord {
                        id = id, source = record.id, kind = "observation", text = options[index]
                    });
                    added++;
                }
            }
            return added;
        }
    }
}
