namespace IMS.Desktop.Services
{
    internal static class ApiErrorDialog
    {
        public static void Show(string action, Exception exception)
        {
            string message = exception switch
            {
                HttpRequestException => $"Cannot connect to the API while trying to {action}.\n" +
                                        "Make sure IMS.API is running and try again.\n\n" +
                                        exception.Message,
                TaskCanceledException => $"The request to {action} timed out. " +
                                         "Please check that IMS.API is running and try again.",
                _ => $"Could not {action}.\n\n{exception.Message}"
            };

            MessageBox.Show(
                message,
                "API Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
