
namespace AvaloniaFMS.Utils;
using System;
using System.Net.Sockets;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading.Tasks;

public static class MinerUtils
{
    /// <summary>
    /// 读取 CGMiner summary 信息
    /// </summary>
   public static async Task<JsonNode?> CgminerSummaryAsync(string ip, int port = 4028, int timeoutMs = 1000)
   {
       TcpClient? client = null;
   
       try
       {
           client = new TcpClient();
           client.ReceiveTimeout = timeoutMs;
           client.SendTimeout = timeoutMs;
   
           await client.ConnectAsync(ip, port);
   
           using var stream = client.GetStream();
   
           var payload = Encoding.UTF8.GetBytes("{\"command\":\"summary\"}");
           await stream.WriteAsync(payload, 0, payload.Length);
   
           var buffer = new byte[4096];
           int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);
   
           var text = Encoding.UTF8.GetString(buffer, 0, bytesRead);
   
           // 1️⃣ 按 NULL 分割
           var nullIndex = text.IndexOf('\0');
           if (nullIndex >= 0)
               text = text.Substring(0, nullIndex);
   
           // 2️⃣ 多个 JSON 拼接，取第一个
           if (text.Contains("}{"))
           {
               var idx = text.IndexOf("}{", StringComparison.Ordinal);
               text = text.Substring(0, idx) + "}";
           }
   
           // 3️⃣ 清理空白
           text = text.Trim();
   
           return JsonNode.Parse(text);
       }
       catch (Exception e)
       {
           Console.WriteLine($"访问 {ip} 时出错: {e.Message}");
           return null;
       }
       finally
       {
           client?.Close();
       }
   }

}
