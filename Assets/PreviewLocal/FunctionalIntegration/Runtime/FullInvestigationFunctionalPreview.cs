using System;
using UnityEngine;
using ConRoi.PreviewLocal.MechTest;
using ConRoi.PreviewLocal.FunctionalIntegration;

namespace ConRoi.Investigation.V36.R107
{
    public sealed partial class FullInvestigationRuntime
    {
        MechParameters previewParameters;
        PreviewLiveTrialKernel previewTrial;
        public bool FunctionalPreviewEnabled => TestOnly && previewParameters!=null;
        public PreviewLiveTrialKernel LivePreviewTrial => previewTrial;
        public void EnableFunctionalPreview(MechParameters parameters)
        {
            if(!TestOnly)throw new InvalidOperationException("Functional preview is TEST ONLY");
            if(parameters==null)throw new ArgumentNullException(nameof(parameters));
            new MechTestModel(parameters); // Validate through the unchanged B2 kernel.
            previewParameters=parameters.Copy();
        }
        FullActionResult StartPreviewTrial(string id)
        {
            previewTrial=new PreviewLiveTrialKernel(id,previewParameters);
            TrialId=id;TrialTime=0;TrialDuration=previewParameters.runDurationSeconds;
            clearAt=float.PositiveInfinity;TrialRunning=true;trialRecorded=false;
            return Done("TEST ONLY: input -> kernel B2; ket qua khong chung minh loi giai.");
        }
        FullActionResult ClearPreviewHolds()
        {
            if(Modal!=FullCaseModal.Reconstruction||previewTrial==null||!previewTrial.CanClear)
                return Fail("trial","Chua co dieu kien giu de bo.");
            previewTrial.Clear();clearAt=TrialTime;TrialRunning=true;
            return Done("Da bo luc giu/moc/chen; quan sat hoi huu han.");
        }
        void AdvancePreviewTrial(float dt)
        {
            previewTrial.Advance(dt);
            TrialTime=(float)previewTrial.Model.Time;
            if(!previewTrial.Done)return;
            TrialRunning=false;
            if(trialRecorded)return;
            string key=TrialId+(float.IsPositiveInfinity(clearAt)?"":"/clear-holds");
            // One observation per protocol ID; a repeat replaces its own observation only.
            state.trials.RemoveAll(t=>t.id==key);
            state.trials.Add(new TrialRecord {id=key,report=previewTrial.Report,
                returnSeconds=(float)previewTrial.Snapshot.delta});
            trialRecorded=true;Publish();
        }
    }
}
