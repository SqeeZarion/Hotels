
using Booking.Domain.Application.UseCases;
using Grpc.Core;

namespace Booking.Grpc.Services;

public sealed class BookingGrpcService : BookingService.BookingServiceBase
{
    private readonly GetUserBookingsUseCase _getUserBookings;

    public BookingGrpcService(GetUserBookingsUseCase getUserBookings)
    {
        _getUserBookings = getUserBookings;
    }

    public override async Task<GetUserBookingsResponse> GetUserBookings(
        GetUserBookingsRequest request,
        ServerCallContext context)
    {
        var userId = Guid.Parse(request.UserId);

        var bookings = await _getUserBookings.ExecuteAsync(userId);

        var response = new GetUserBookingsResponse();
        response.Bookings.AddRange(bookings.Select(b => new BookingItem
        {
            BookingId = b.Id.ToString(),
            RoomId = b.RoomId.ToString(),
            CheckIn = b.CheckIn.ToString("O"),
            CheckOut = b.CheckOut.ToString("O")
        }));

        return response;
    }
}