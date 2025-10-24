using System;

static class LogLine
{
    public static string Message(string logLine)
    {
        string[] partes = logLine.Split(":");
        return partes[1].Trim();
    }
    public static string LogLevel(string logLine)
    {
        int inicio = logLine.IndexOf('[') + 1;
        int fim = logLine.IndexOf(']');        
        string nivel = logLine.Substring(inicio, fim - inicio);

        return nivel.ToLower();
    }

    public static string Reformat(string logLine)
    {
        string mensagem = Message(logLine);
        string nivel = LogLevel(logLine);
        return $"{mensagem} ({nivel})";
    }
}
