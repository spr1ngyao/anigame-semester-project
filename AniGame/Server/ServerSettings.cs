namespace AniGame.Server;

public class ServerSettings
{
    public string Address { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 8888;
    public string StaticDirectory { get; set; } = "wwwroot";
}