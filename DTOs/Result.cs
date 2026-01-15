namespace Backend.DTOs
{
    public static class Result
    {
        public static IResult Ok(object? data = null)
        {
            return Results.Ok(new { success = true, data });
        }

        public static IResult UnprocessableEntity(string message)
        {
            return Results.UnprocessableEntity(new { success = false, error = message });
        }
    }
}
