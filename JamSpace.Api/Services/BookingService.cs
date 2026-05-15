using Microsoft.EntityFrameworkCore;
using JamSpace.Shared.Data;
using JamSpace.Shared.Models;
using JamSpace.Shared.DTOs;

namespace JamSpace.Api.Services;

public class BookingService : IBookingService
{
    private readonly JamSpaceDbContext _context;

    public BookingService(JamSpaceDbContext context)
    {
        _context = context;
    }

    public async Task<BookingResponseDto> CreateBookingAsync(BookingRequestDto request)
    {
        // 1. Validate Time
        if (request.StartTime >= request.EndTime)
        {
            return new BookingResponseDto { IsSuccess = false, Message = "Start time must be before end time." };
        }

        // 2. Check Room Conflict
        var roomConflict = await _context.Bookings
            .AnyAsync(b => b.RoomId == request.RoomId &&
                           b.BookingDate.Date == request.Date.Date &&
                           b.Status != BookingStatusEnum.Cancelled &&
                           b.StartTime < request.EndTime &&
                           b.EndTime > request.StartTime);

        if (roomConflict)
        {
            return new BookingResponseDto { IsSuccess = false, Message = "The selected room is already booked during this time." };
        }

        // 3. Smart Equipment Conflict Detection
        foreach (var eqRequest in request.Equipment)
        {
            if (eqRequest.Quantity <= 0) continue;

            var equipment = await _context.Equipment.FindAsync(eqRequest.EquipmentId);
            if (equipment == null)
                return new BookingResponseDto { IsSuccess = false, Message = $"Equipment ID {eqRequest.EquipmentId} not found." };

            // Find all overlapping bookings that rented this specific equipment
            var overlappingQuantity = await _context.BookingEquipment
                .Where(be => be.EquipmentId == eqRequest.EquipmentId &&
                             be.Booking.BookingDate.Date == request.Date.Date &&
                             be.Booking.Status != BookingStatusEnum.Cancelled &&
                             be.Booking.StartTime < request.EndTime &&
                             be.Booking.EndTime > request.StartTime)
                .SumAsync(be => be.Quantity);

            if ((equipment.TotalQuantity - overlappingQuantity) < eqRequest.Quantity)
            {
                return new BookingResponseDto 
                { 
                    IsSuccess = false, 
                    Message = $"Conflict: Not enough '{equipment.EquipmentName}' available. Requested {eqRequest.Quantity}, but only {equipment.TotalQuantity - overlappingQuantity} remaining during this time slot."
                };
            }
        }

        // 4. Get Room to snapshot rate
        var room = await _context.Rooms.FindAsync(request.RoomId);
        if (room == null)
            return new BookingResponseDto { IsSuccess = false, Message = "Room not found." };

        // 5. Create the Booking Transaction
        var booking = new Booking
        {
            RoomId = request.RoomId,
            BandId = request.BandId,
            BookedByUserId = request.BookedByUserId,
            BookingDate = request.Date.Date,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            BookingSource = request.BookingSource,
            RoomRateSnapshot = room.HourlyRate,
            Status = BookingStatusEnum.Pending,
            PaymentStatus = PaymentStatusEnum.Unpaid
        };

        // Add equipment items
        foreach (var eqRequest in request.Equipment)
        {
            if (eqRequest.Quantity <= 0) continue;
            
            var eq = await _context.Equipment.FindAsync(eqRequest.EquipmentId);
            if (eq != null)
            {
                booking.BookingEquipments.Add(new BookingEquipment
                {
                    EquipmentId = eqRequest.EquipmentId,
                    Quantity = eqRequest.Quantity,
                    HourlyRateSnapshot = eq.HourlyRate
                });
            }
        }

        _context.Bookings.Add(booking);
        await _context.SaveChangesAsync();

        return new BookingResponseDto { IsSuccess = true, Message = "Booking successfully created.", BookingId = booking.BookingId };
    }

    public async Task<IEnumerable<BookingSummaryDto>> GetBookingsByDateAsync(DateTime date)
    {
        return await _context.Bookings
            .Include(b => b.Room)
            .Include(b => b.Band)
            .Where(b => b.BookingDate.Date == date.Date && b.Status != BookingStatusEnum.Cancelled)
            .Select(b => new BookingSummaryDto
            {
                BookingId = b.BookingId,
                RoomId = b.RoomId,
                RoomName = b.Room.RoomName,
                BandName = b.Band != null ? b.Band.BandName : "Walk-in",
                StartTime = b.StartTime,
                EndTime = b.EndTime,
                Status = b.Status
            })
            .ToListAsync();
    }
}
