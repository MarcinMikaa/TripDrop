namespace TripDrop.Application.Trips
{
    public static class TripRules
    {
        public const int NameMaxLength = 200;
        public const int DescriptionMaxLength = 1000;
        public const int PointNameMaxLength = 200;

        public static string NormalizeName(string? name) => name?.Trim() ?? string.Empty;

        public static string? NormalizeDescription(string? description)
        {
            var trimmed = description?.Trim();
            return string.IsNullOrEmpty(trimmed) ? null : trimmed;
        }

        public static string? ValidateDetails(string name, string? description, DateTime? startDate, DateTime? endDate)
        {
            if (name.Length == 0)
                return "Podaj nazwę wycieczki.";

            if (name.Length > NameMaxLength)
                return $"Nazwa wycieczki może mieć najwyżej {NameMaxLength} znaków.";

            if (description is not null && description.Length > DescriptionMaxLength)
                return $"Opis może mieć najwyżej {DescriptionMaxLength} znaków.";

            if (startDate.HasValue && endDate.HasValue && endDate.Value.Date < startDate.Value.Date)
                return "Data zakończenia nie może być wcześniejsza niż data rozpoczęcia.";

            return null;
        }

        public static string? ValidatePoint(string name, int? dayIndex)
        {
            if (name.Length > PointNameMaxLength)
                return $"Nazwa punktu może mieć najwyżej {PointNameMaxLength} znaków.";

            if (dayIndex is < 0)
                return "Nieprawidłowy dzień wycieczki.";

            return null;
        }

        public static string? ValidateCoordinates(double latitude, double longitude)
        {
            if (!double.IsFinite(latitude) || !double.IsFinite(longitude) ||
                latitude is < -90 or > 90 || longitude is < -180 or > 180)
                return "Nieprawidłowe współrzędne.";

            return null;
        }
    }
}
