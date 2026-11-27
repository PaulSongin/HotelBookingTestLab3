using System;
using System.Collections.Generic;

namespace HotelsManager
{
    public class Booking
    {
        private static int _nextId = 1;
        private readonly List<INotification> _notifications = new List<INotification>();

        public int BookingId { get; }
        public IRoom Room { get; }
        public string GuestName { get; }
        public string GuestEmail { get; }
        public DateTime CheckIn { get; }
        public DateTime CheckOut { get; }
        public decimal TotalPrice { get; }
        public bool IsConfirmed { get; private set; }
        public bool IsCancelled { get; private set; }

        public Booking(IRoom room, string guestName, string guestEmail, DateTime checkIn, DateTime checkOut, IPriceStrategy priceStrategy)
        {
            if (room == null) throw new ArgumentNullException(nameof(room));
            if (string.IsNullOrWhiteSpace(guestName)) throw new ArgumentException("Имя гостя не может быть пустым.", nameof(guestName));
            if (string.IsNullOrWhiteSpace(guestEmail)) throw new ArgumentException("Email гостя не может быть пустым.", nameof(guestEmail));
            if (checkOut <= checkIn) throw new ArgumentException("Дата выезда должна быть позже даты заезда.", nameof(checkOut));
            if (priceStrategy == null) throw new ArgumentNullException(nameof(priceStrategy));

            BookingId = _nextId++;
            Room = room;
            GuestName = guestName;
            GuestEmail = guestEmail;
            CheckIn = checkIn;
            CheckOut = checkOut;

            int days = (checkOut.Date - checkIn.Date).Days;
            if (days <= 0) days = 1;
            TotalPrice = priceStrategy.CalculatePrice(room.BasePrice, days, checkIn);
        }

        public void Subscribe(INotification notification)
        {
            if (notification != null && !_notifications.Contains(notification))
            {
                _notifications.Add(notification);
            }
        }

        public void Unsubscribe(INotification notification)
        {
            _notifications.Remove(notification);
        }

        public void Confirm()
        {
            if (IsCancelled)
                throw new InvalidOperationException("Невозможно подтвердить отменённое бронирование.");
            if (IsConfirmed)
                return;

            IsConfirmed = true;
            Room.IsAvailable = false;
            Notify($"Бронирование #{BookingId} подтверждено. Номер {Room.RoomNumber} ({Room.Type}), заезд {CheckIn:dd.MM.yyyy}, выезд {CheckOut:dd.MM.yyyy}. К оплате: {TotalPrice} руб.");
        }

        public void Cancel()
        {
            if (IsCancelled)
                return;

            IsCancelled = true;
            IsConfirmed = false;
            Room.IsAvailable = true;
            Notify($"Бронирование #{BookingId} отменено. Номер {Room.RoomNumber} снова доступен.");
        }

        private void Notify(string message)
        {
            foreach (var notification in _notifications)
            {
                notification.Send(message, GuestEmail);
            }
        }
    }
}
