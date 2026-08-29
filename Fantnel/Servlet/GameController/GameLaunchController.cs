using Microsoft.AspNetCore.Mvc;
using Nirvana.Common.Utils.CodeTools;
using Nirvana.Public.Manager;
using Nirvana.Public.Message;

namespace Fantnel.Servlet.GameController;

// game-launch
[ApiController]
[Route("[controller]")]
public class GameLaunchController : ControllerBase {
    [HttpGet("/api/gamelaunch/launch")]
    public IActionResult LaunchGame([FromQuery] string id, [FromQuery] string name, [FromQuery] string mode = "net")
    {
        LaunchMessage.LaunchGame(id, name, mode).GetAwaiter().GetResult();
        return Ok(Code.ToJson(ErrorCode.Success));
    }

    // 半自动托盒代理 (启动白端 + SakuraTools 注入器)
    [HttpGet("/api/gamelaunch/semilaunch")]
    public IActionResult LaunchSemiAutoProxyGame([FromQuery] string id, [FromQuery] string name, [FromQuery] string mode = "net")
    {
        LaunchMessage.LaunchSemiAutoProxyGame(id, name, mode).GetAwaiter().GetResult();
        return Ok(Code.ToJson(ErrorCode.Success));
    }

    [HttpGet("/api/gamelaunch/get")]
    public IActionResult GetLauncherService()
    {
        var list = ActiveGameAndProxies.GetAllLaunchers();
        return Ok(Code.ToJson(ErrorCode.Success, list));
    }

    [HttpGet("/api/gamelaunch/close")]
    public IActionResult CloseGame([FromQuery] int id)
    {
        ActiveGameAndProxies.CloseGame(id);
        return Ok(Code.ToJson(ErrorCode.Success));
    }
}