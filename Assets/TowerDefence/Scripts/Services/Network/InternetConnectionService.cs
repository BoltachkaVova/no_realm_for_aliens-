using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

namespace TowerDefence.Scripts.Services.Network
{
    public sealed class InternetConnectionService
    {
        private readonly string _probeUrl;
        private readonly TimeSpan _checkInterval;

        public TypeConnectionStatus Status { get; private set; }
        public event Action<TypeConnectionStatus> StatusChanged;

        public InternetConnectionService(string probeUrl, TimeSpan checkInterval)
        {
            _probeUrl = probeUrl;
            _checkInterval = checkInterval;
        }

        public async UniTask MonitorAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                var newStatus = await CheckAsync(cancellationToken);
                cancellationToken.ThrowIfCancellationRequested();

                if (Status != newStatus)
                {
                    Status = newStatus;
                    StatusChanged?.Invoke(newStatus);
                }

                await UniTask.Delay(
                    _checkInterval,
                    ignoreTimeScale: true,
                    cancellationToken: cancellationToken);
            }
        }

        private async UniTask<TypeConnectionStatus> CheckAsync(
            CancellationToken cancellationToken)
        {
            using var request = UnityWebRequest.Get(_probeUrl);
            request.timeout = 5;
            request.redirectLimit = 0;

            try
            {
                await request.SendWebRequest().ToUniTask(
                    cancellationToken: cancellationToken);

                return request.responseCode == 204
                    ? TypeConnectionStatus.Online
                    : TypeConnectionStatus.Offline;
            }
            catch (UnityWebRequestException)
            {
                return TypeConnectionStatus.Offline;
            }
        }
    }
}