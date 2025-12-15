using Newtonsoft.Json;
using System.IO;
using System.Net.Http;
using System.Threading;

//https://www.myinstants.com/en/index/vn/

using HttpClient httpclient = new HttpClient();
string json_text = await File.ReadAllTextAsync("myinstants_soundEffectUrl.json");
List<string> urls = JsonConvert.DeserializeObject<List<string>>(json_text)!;

Directory.CreateDirectory(".\\Files");
using SemaphoreSlim semaphoreSlim = new SemaphoreSlim(10, 10);

List<Task> tasks = new List<Task>();
foreach (var url in urls)
{
    await semaphoreSlim.WaitAsync();

    string url_ = url;
    tasks.Add(Task.Run(async () =>
    {
        try
        {
            await DownloadAsync(url_);
        }
        finally
        {
            semaphoreSlim.Release();
        }
    }));
}
await Task.WhenAll(tasks);
Console.WriteLine($"Download Completed");


async Task DownloadAsync(string url)
{
    FileInfo fileInfo = new FileInfo(url);
    var filePath = new FileInfo($".\\Files\\{fileInfo.Name}");
    if (filePath.Exists)
        return;

    Console.WriteLine($"Download: {fileInfo.Name}");
    using HttpRequestMessage httpRequestMessage = new HttpRequestMessage(HttpMethod.Get, "https://www.myinstants.com" + url);
    using HttpResponseMessage httpResponseMessage = await httpclient.SendAsync(httpRequestMessage);
    httpResponseMessage.EnsureSuccessStatusCode();
    using Stream stream = await httpResponseMessage.Content.ReadAsStreamAsync();
    using FileStream fileStream = new FileStream(filePath.FullName, FileMode.Create, FileAccess.Write, FileShare.Read);
    await stream.CopyToAsync(fileStream);
}