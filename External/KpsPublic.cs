// NOTE: This is a minimal stub to allow compilation. Replace with dotnet-svcutil output.
// dotnet-svcutil https://tckimlik.nvi.gov.tr/service/kpspublic.asmx?wsdl --namespace *,Nowadays.API.KpsPublic --output ./External/KpsPublic.cs

namespace Nowadays.API.KpsPublic
{
    public class KPSPublicSoapClient
    {
        public Task<bool> TCKimlikNoDogrulaAsync(long TCKimlikNo, string Ad, string Soyad, int DogumYili)
        {
            // This stub always returns true to not block development. Replace with real client.
            return Task.FromResult(true);
        }
    }
}




