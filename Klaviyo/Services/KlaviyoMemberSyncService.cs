using KlaviyoTest.Klaviyo.Mappers;

namespace KlaviyoTest.Klaviyo.Services;

public class KlaviyoMemberSyncService : IKlaviyoMemberSyncService
{
    private readonly IKlaviyoMemberMapper _memberMapper;
    private readonly IKlaviyoApiClient _klaviyoApiClient;

    public KlaviyoMemberSyncService(
        IKlaviyoMemberMapper memberMapper,
        IKlaviyoApiClient klaviyoApiClient)
    {
        _memberMapper = memberMapper;
        _klaviyoApiClient = klaviyoApiClient;
    }

    public async Task SyncMemberAsync(int connectionId, int memberId, string accessToken)
    {
        var payload = await _memberMapper.GetMemberAsync(connectionId, memberId);
        var response = await _klaviyoApiClient.CreateOrUpdateProfileAsync(payload, accessToken);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Klaviyo synchronization failed for member {memberId}. " +
                $"Status code: {(int)response.StatusCode}. Response: {error}");
        }
    }
}