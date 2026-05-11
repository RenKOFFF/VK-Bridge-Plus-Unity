using System;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;

namespace Renkoff.VKBridgeUnity.Samples.VContainerGameFlow
{
    public sealed class VkGameBootstrapper : MonoBehaviour
    {
        private IVkGameStartupService _startupService;
        private IVkScoreService _scoreService;
        private VkGameFlowSettings _settings;

        [Inject]
        public void Construct(
            IVkGameStartupService startupService,
            IVkScoreService scoreService,
            VkGameFlowSettings settings)
        {
            _startupService = startupService;
            _scoreService = scoreService;
            _settings = settings;
        }

        private async void Start()
        {
            if (!_settings.runOnStart)
                return;

            try
            {
                var session = await _startupService.InitializeAsync(this.GetCancellationTokenOnDestroy());

                if (_settings.sendTestRecordOnStart)
                    await _scoreService.SubmitScoreAsync(session.game_id, _settings.testScore, this.GetCancellationTokenOnDestroy());
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
            }
        }
    }
}
