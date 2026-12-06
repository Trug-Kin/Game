namespace ConRoi.Gameplay.EditorChecks
{
    // Editor-only identifiers shared by menu registrations and diagnostic callers.
    // A menu entry is not authoring permission. Legacy builders remain unaccepted;
    // current scenes, objects and references must still be authored in the Editor GUI.
    public static class InvestigationEditorMenus
    {
        public const string Baseline = "CON RỐI/Validation/Run baseline API and RAM";
        public const string WindowsBuild = "CON RỐI/Validation/Build Windows verification";
        public const string RamTests = "CON RỐI/Validation/Investigation/Run RAM tests";
        public const string Sandbox = "CON RỐI/Development/Investigation sandbox (unaccepted)";
        public const string LegacyPlay = "CON RỐI/Development/Legacy gameplay Play session (unaccepted)";
        public const string LegacyPrepare = "CON RỐI/Development/Legacy route/Prepare fixture (automated authoring)";
        public const string LegacyInspect = "CON RỐI/Diagnostics/Legacy route/Inspect scene";
        public const string Sweep = "CON RỐI/Diagnostics/Investigation/Run instrumented sweep";
        public const string RamOriginal = "CON RỐI/Diagnostics/Investigation/RAM round-trip original";
        public const string RamCorrected = "CON RỐI/Diagnostics/Investigation/RAM round-trip corrected";
        public const string WorkshopCapture = "CON RỐI/Diagnostics/Workshop/Capture configured views";
        public const string WorkshopFps = "CON RỐI/Diagnostics/Workshop/Measure configured FPS";
        public const string LegacyAssembly = "CON RỐI/Development/Legacy journey assembly (automated authoring)";
        public const string MenuContract = "CON RỐI/Validation/Check Editor menu contract";
    }
}
