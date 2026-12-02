using System;
using ConRoi.Investigation;
namespace ConRoi.Investigation.V36.R107
{
    public sealed partial class FullInvestigationRuntime
    {
        public bool InvestigationModelActive {get;private set;}
        public Func<string,FullActionResult> InvestigationProfileSave;
        public Func<string,bool,FullActionResult> InvestigationProfileLoad;
        public void EnableInvestigationModel()
        {
            if(!TestOnly)throw new InvalidOperationException("Investigation model validation is pending");
            InvestigationModelActive=true;
            previewTrial=null;previewParameters=null;
            TrialRunning=false;MediaPlaying=false;
        }
        public void RestoreInvestigationBaseState(string json)
        {
            if(!InvestigationModelActive)throw new InvalidOperationException("Prototype37 not active");
            var incoming=ParseSave(json); // Original namespace/schema validator, no migration/write.
            state=incoming;ResetTransient();Publish(false);
        }
    }
}
