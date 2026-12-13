using System;
using ConRoi.Investigation.V36.R107;

namespace ConRoi.Core
{
    // A state/permission contract for travel inside the existing authored Investigation scene.
    // No session ownership, scene loading, source grants, pose/ref writes or Unity authoring.
    public static class SceneTransitionContract
    {
        public static FullActionResult Check(FullInvestigationRuntime runtime, string destination,
            bool destinationBound, bool fromPauseMenu = false)
        {
            if (runtime == null) return FullActionResult.Fail("session", "Phiên điều tra chưa sẵn sàng.");
            if (string.IsNullOrWhiteSpace(destination) || !Array.Exists(runtime.GetLocations(), l => l.id == destination))
                return FullActionResult.Fail("unknown-location", "Không có địa điểm này trong tuyến.");
            if (!destinationBound) return FullActionResult.Fail("configuration", "Địa điểm chưa có vùng và điểm vào được cấu hình.");
            if (runtime.Modal != FullCaseModal.None) return FullActionResult.Fail("modal", "Hãy đóng thao tác hiện tại trước khi chuyển nơi.");
            if (runtime.Paused && !fromPauseMenu) return FullActionResult.Fail("paused", "Hãy tiếp tục trò chơi trước khi thao tác.");
            if (fromPauseMenu && !runtime.Paused) return FullActionResult.Fail("context", "Menu địa điểm không còn mở.");
            // Reuse the existing viewed/permission/heard/finalized rules. Never award a prerequisite.
            if (!runtime.CanTravel(destination)) return FullActionResult.Fail("locked", "Chưa có đầu mối hoặc điều kiện để tới nơi này.");
            return FullActionResult.Ok("Có thể chuyển địa điểm.");
        }

        public static FullActionResult TryTransition(FullInvestigationRuntime runtime, string destination,
            bool destinationBound, bool fromPauseMenu = false)
        {
            var check = Check(runtime, destination, destinationBound, fromPauseMenu);
            if (!check.Success) return check; // In particular, a refused menu request stays paused.
            bool wasPaused = runtime.Paused;
            if (wasPaused) runtime.SetPaused(false);
            var result = runtime.TryTravel(destination); // Rechecks access at the commit point.
            if (!result.Success && wasPaused) runtime.SetPaused(true);
            return result;
        }
    }
}
