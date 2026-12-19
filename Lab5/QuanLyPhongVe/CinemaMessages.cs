using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task_4;

internal static class CinemaMessages
{
    internal static JsonSerializerOptions CatalogJson { get; } = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    internal static IReadOnlyDictionary<string, decimal> SeatFactors { get; } =
        new Dictionary<string, decimal>
        {
            ["A1"] = 0.25m, ["A2"] = 1m, ["A3"] = 1m, ["A4"] = 1m, ["A5"] = 0.25m,
            ["B1"] = 1m, ["B2"] = 2m, ["B3"] = 2m, ["B4"] = 2m, ["B5"] = 1m,
            ["C1"] = 0.25m, ["C2"] = 1m, ["C3"] = 1m, ["C4"] = 1m, ["C5"] = 0.25m
        };

    // command là tên lệnh TCP. payload được chuyển sang JSON để gửi trên cùng một dòng.
    internal static string Encode<T>(string command, T payload) =>
        command + "|" + JsonSerializer.Serialize(payload);

    // Tính giá theo giá gốc và mã ghế. Client và server dùng chung cách làm tròn đến đồng.
    internal static decimal PriceForSeat(decimal basePrice, string seat) =>
        decimal.Round(basePrice * SeatFactors[seat], 0, MidpointRounding.AwayFromZero);
}

// Seats là mã các ghế đã chọn. StaffTicket có giá trị khi nhân viên đặt hộ để server tìm client nhận.
internal sealed record BookingRequest(string Customer, string Title, int Room, string[] Seats, Guid? StaffTicket, string Email);
internal sealed record SeatCharge(string Seat, decimal Factor, decimal Price);
internal sealed record TicketInvoice(Guid Id, string Customer, string Title, int Room, SeatCharge[] Seats)
{
    public decimal Total => Seats.Sum(seat => seat.Price);
}

internal sealed record BookingNotice(string Title, int Room, string[] Seats);
internal sealed record BookingFilm(string Title, decimal BasePrice, int[] Rooms);
internal sealed record PaymentError(Guid InvoiceId, string Message);

// writer gửi dữ liệu trên kết nối TCP. address là địa chỉ hiển thị khi chọn client nhận hóa đơn.
internal sealed class CinemaConnection(StreamWriter writer, string address)
{
    private readonly SemaphoreSlim sendLock = new(1);
    internal string Address { get; } = address;

    // Gửi lần lượt các dòng trong messages để hai lượt gửi trên cùng một kết nối không bị xen vào nhau.
    internal async Task<bool> SendAsync(params string[] messages)
    {
        await sendLock.WaitAsync();
        try
        {
            foreach (string message in messages)
                await writer.WriteLineAsync(message);
            return true;
        }
        catch (IOException)
        {
            return false;
        }
        catch (ObjectDisposedException)
        {
            return false;
        }
        finally
        {
            sendLock.Release();
        }
    }
}
internal sealed record BookingHelp(string Customer, string Email);
