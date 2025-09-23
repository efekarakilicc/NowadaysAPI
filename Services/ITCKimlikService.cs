using Nowadays.API.KpsPublic;
using Microsoft.Extensions.Hosting;

namespace Nowadays.API.Services
{
    public interface ITCKimlikService
    {
        Task<bool> ValidateAsync(string tcKimlikNo, string firstName, string lastName, int birthYear, CancellationToken cancellationToken = default);
    }

    public sealed class TCKimlikService : ITCKimlikService
    {
        private readonly KPSPublicSoapClient _client;
        private readonly bool _isDevelopment;

        public TCKimlikService(KPSPublicSoapClient client, IHostEnvironment env)
        {
            _client = client;
            _isDevelopment = env?.IsDevelopment() == true;
        }

        public Task<bool> ValidateAsync(string tcKimlikNo, string firstName, string lastName, int birthYear, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(tcKimlikNo) || string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            {
                return Task.FromResult(false);
            }

            
            if (tcKimlikNo.Length != 11) return Task.FromResult(false);
            if (!ulong.TryParse(tcKimlikNo, out _)) return Task.FromResult(false);

            var tc = long.Parse(tcKimlikNo);
            return _client.TCKimlikNoDogrulaAsync(tc, firstName.ToUpperInvariant(), lastName.ToUpperInvariant(), birthYear);
        }

        private static bool IsElevenDigits(string tcKimlikNo)
        {
            
            if (tcKimlikNo.Length != 11 || tcKimlikNo[0] == '0') return false;
            if (!ulong.TryParse(tcKimlikNo, out _)) return false;
            return true;
        }

        private static bool IsChecksumValid(string tcKimlikNo)
        {
            int[] d = tcKimlikNo.Select(c => c - '0').ToArray();
            int oddSum = d[0] + d[2] + d[4] + d[6] + d[8];
            int evenSum = d[1] + d[3] + d[5] + d[7];
            int d10 = ((oddSum * 7) - evenSum) % 10;
            if (d10 < 0) d10 += 10;
            if (d10 != d[9]) return false;

            int d11 = (d.Take(10).Sum()) % 10;
            return d11 == d[10];
        }
    }
}


