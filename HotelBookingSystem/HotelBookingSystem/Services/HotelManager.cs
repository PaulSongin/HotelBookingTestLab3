using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelsManager
{
    public class HotelManager
    {
        private List<IRoom> _rooms = new List<IRoom>();
        private List<Booking> _bookings = new List<Booking>();
        private NotificationManager _notificationManager;

        public HotelManager(NotificationManager notificationManager)
        {
            _notificationManager = notificationManager;
        }

        public void AddRoom(IRoom room)
        {
            _rooms.Add(room);
        }

        public List<IRoom> FindAvailableRooms()
        {
            //логика поиска доступных номеров
            return _rooms.Where(room => room.IsAvailable).ToList();
        }

        public List<IRoom> FindAvailableRooms(RoomType roomType)
        {
            return _rooms.Where(room => room.IsAvailable && room.Type == roomType).ToList();
        }

        public List<IRoom> FindAvailableRooms(int minCapacity, decimal? maxPrice = null)
        {
            return _rooms.Where(room =>
                room.IsAvailable &&
                room.Capacity >= minCapacity &&
                (!maxPrice.HasValue || room.BasePrice <= maxPrice.Value)).ToList();
        }

        public Booking CreateBooking(string roomNumber, string guestName, string guestEmail,
                                   DateTime checkIn, DateTime checkOut, IPriceStrategy priceStrategy)
        {
            var room = _rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
            if (room == null)
                throw new InvalidOperationException($"Номер {roomNumber} не найден.");
            if (!room.IsAvailable)
                throw new InvalidOperationException($"Номер {roomNumber} уже занят.");

            var booking = new Booking(room, guestName, guestEmail, checkIn, checkOut, priceStrategy);
            booking.Subscribe(new EmailNotification());
            booking.Subscribe(new SMSNotification());
            booking.Subscribe(new PushNotification());

            _bookings.Add(booking);
            _notificationManager.Broadcast($"Создано новое бронирование #{booking.BookingId} для {guestName} (номер {roomNumber}).", guestEmail);
            return booking;
        }

        public void ShowHotelStatus()
        {
            Console.WriteLine($"Всего номеров в отеле: {_rooms.Count}");
            Console.WriteLine($"Доступно номеров: {_rooms.Count(r => r.IsAvailable)}");
            Console.WriteLine($"Занято номеров: {_rooms.Count(r => !r.IsAvailable)}");
            Console.WriteLine($"Всего бронирований: {_bookings.Count} (подтверждено: {_bookings.Count(b => b.IsConfirmed)}, отменено: {_bookings.Count(b => b.IsCancelled)})");
        }

        public Dictionary<RoomType, int> GetRoomStatistics()
        {
            return _rooms
                .GroupBy(r => r.Type)
                .ToDictionary(g => g.Key, g => g.Count());
        }
    }
}
