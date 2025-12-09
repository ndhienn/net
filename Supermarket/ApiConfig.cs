public static class ApiConfig
{
    // Cổng của Gateway (ví dụ 5000 hoặc 8080 - xem trong docker-compose)
    private const string GatewayPort = "8080"; 

    public static string BaseUrl
    {
        get
        {
            #if __ANDROID__
                return $"http://10.0.2.2:{GatewayPort}"; // IP đặc biệt cho Emulator
            #else
                return $"http://localhost:{GatewayPort}"; // Windows/Web
            #endif
        }
    }
}