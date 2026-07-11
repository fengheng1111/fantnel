# Fantnel API 接口文档

> 本文档基于 `api.old.txt` 原始接口说明整理而成，规范了请求方式、参数定义、响应结构与示例。
>
> - **服务名称**：Fantnel（涅槃科技旗下开端工具）
> - **文档版本**：v2026.7.11
> - **Base URL**：`{baseUrl}`（默认本地调试地址为 `http://localhost:13521`）

***

## 目录

- [通用说明](#通用说明)
  - [Base URL](#base-url)
  - [通用响应结构](#通用响应结构)
  - [错误码定义](#错误码定义)
  - [通用数据模型](#通用数据模型)
- [一、主页接口](#一主页接口)
  - [1.1 获取主页基础信息](#11-获取主页基础信息)
- [二、游戏账号接口](#二游戏账号接口)
  - [2.1 获取游戏账号列表](#21-获取游戏账号列表)
  - [2.2 获取已登录成功的游戏账号](#22-获取已登录成功的游戏账号)
  - [2.3 登录指定账号](#23-登录指定账号)
  - [2.4 设置优先账号](#24-设置优先账号)
  - [2.5 获取优先账号信息](#25-获取优先账号信息)
  - [2.6 删除游戏账号](#26-删除游戏账号)
  - [2.7 添加游戏账号](#27-添加游戏账号)
  - [2.8 更新游戏账号](#28-更新游戏账号)
  - [2.9 自动验证并登录指定账号](#29-自动验证并登录指定账号)
  - [2.10 切换账号（未登录自动登录）](#210-切换账号未登录自动登录)
  - [2.11 随机登录游戏账号](#211-随机登录游戏账号)
  - [2.12 获取 4399 登录验证码图片](#212-获取-4399-登录验证码图片)
  - [2.13 自动获取 4399 验证码内容](#213-自动获取-4399-验证码内容)
  - [2.14 提交 4399 验证码内容](#214-提交-4399-验证码内容)
- [三、网络服务器接口](#三网络服务器接口)
  - [3.1 获取网络服务器列表](#31-获取网络服务器列表)
  - [3.2 获取网络服务器详细信息](#32-获取网络服务器详细信息)
  - [3.3 获取用户在网络服务器上的信息](#33-获取用户在网络服务器上的信息)
  - [3.4 启动代理（网络/租赁服务器）](#34-启动代理网络租赁服务器)
  - [3.5 添加网络服务器角色名称](#35-添加网络服务器角色名称)
- [四、租赁服务器接口](#四租赁服务器接口)
  - [4.1 获取租赁服务器列表](#41-获取租赁服务器列表)
  - [4.2 获取租赁服务器详细信息](#42-获取租赁服务器详细信息)
  - [4.3 租赁服务器排序](#43-租赁服务器排序)
  - [4.4 获取用户在租赁服务器上的信息](#44-获取用户在租赁服务器上的信息)
  - [4.5 添加租赁服务器角色名称](#45-添加租赁服务器角色名称)
- [五、游戏皮肤接口](#五游戏皮肤接口)
  - [5.1 获取游戏皮肤列表](#51-获取游戏皮肤列表)
  - [5.2 根据名称搜索游戏皮肤](#52-根据名称搜索游戏皮肤)
  - [5.3 获取皮肤详细信息](#53-获取皮肤详细信息)
  - [5.4 设置优先账号的游戏皮肤](#54-设置优先账号的游戏皮肤)
- [六、游戏启动接口](#六游戏启动接口)
  - [6.1 启动游戏](#61-启动游戏)
  - [6.2 获取已启动的游戏信息](#62-获取已启动的游戏信息)
  - [6.3 关闭指定游戏](#63-关闭指定游戏)
- [七、代理服务接口](#七代理服务接口)
  - [7.1 获取已启动的代理信息](#71-获取已启动的代理信息)
  - [7.2 关闭指定代理](#72-关闭指定代理)
- [八、代理插件接口](#八代理插件接口)
  - [8.1 获取已安装的代理插件](#81-获取已安装的代理插件)
  - [8.2 切换代理插件状态](#82-切换代理插件状态)
  - [8.3 删除代理插件](#83-删除代理插件)
  - [8.4 获取服务器可安装插件](#84-获取服务器可安装插件)
- [九、插件商城接口](#九插件商城接口)
  - [9.1 获取代理插件商城列表](#91-获取代理插件商城列表)
  - [9.2 获取代理插件详细信息](#92-获取代理插件详细信息)
  - [9.3 安装代理插件](#93-安装代理插件)
- [十、主题接口](#十主题接口)
  - [10.1 获取当前主题](#101-获取当前主题)
  - [10.2 设置主题名称](#102-设置主题名称)
  - [10.3 切换主题（上传主题文件）](#103-切换主题上传主题文件)
- [十一、涅槃账号接口](#十一涅槃账号接口)
  - [11.1 登录涅槃账号](#111-登录涅槃账号)
  - [11.2 获取涅槃账号信息](#112-获取涅槃账号信息)
  - [11.3 获取配置信息](#113-获取配置信息)
  - [11.4 添加配置选项](#114-添加配置选项)
  - [11.5 设置配置选项](#115-设置配置选项)
  - [11.6 登出涅槃账号](#116-登出涅槃账号)
- [十二、系统接口](#十二系统接口)
  - [12.1 获取版本与系统信息](#121-获取版本与系统信息)
  - [12.2 获取日志信息](#122-获取日志信息)
- [十三、窗口消息通信](#十三窗口消息通信)
  - [13.1 通信机制说明](#131-通信机制说明)
  - [13.2 初始化窗口模式](#132-初始化窗口模式)
  - [13.3 窗口最小化](#133-窗口最小化)
  - [13.4 窗口关闭](#134-窗口关闭)
  - [13.5 窗口拖动 - 鼠标按下](#135-窗口拖动---鼠标按下)
  - [13.6 窗口拖动 - 鼠标移动](#136-窗口拖动---鼠标移动)
- [附录：错误码速查表](#附录错误码速查表)

***

## 通用说明

### Base URL

所有 HTTP 接口的 Base URL 统一记为：

```
{baseUrl}
```

- 默认本地调试地址：`http://localhost:13521`
- 实际部署时请替换为目标服务器地址。
- 除特别说明外，所有接口均返回 JSON 格式数据。

### 通用响应结构

绝大多数接口遵循统一的响应包装格式：

| 字段     | 类型                             | 说明                                       |
| ------ | ------------------------------ | ---------------------------------------- |
| `code` | integer                        | 状态码，`1` 表示成功，其他值表示失败（详见 [错误码定义](#错误码定义)） |
| `msg`  | string                         | 状态描述，成功时通常为 `"成功"`                       |
| `data` | object / array / string / null | 业务数据，结构视接口而定                             |

少数接口（如 `/api/home`、`/api/gameserver/launch`、`/api/server/get`）的响应结构略有差异，已在对应接口章节中明确标注。

### 错误码定义

| code | 含义    | 触发场景              |
| ---- | ----- | ----------------- |
| `1`  | 成功    | 业务执行成功            |
| `5`  | 初始化窗口 | 窗口消息通信中初始化窗口模式时返回 |

> 说明：原文档未列出完整的业务错误码集合，建议后续补充 `0`、`-1` 等错误码的具体语义。

### 通用数据模型

#### GameAccount（游戏账号）

| 字段         | 类型             | 说明                                              |
| ---------- | -------------- | ----------------------------------------------- |
| `name`     | string         | 账号别名（用户自定义名称）                                   |
| `account`  | string         | 账号主体（手机号 / 邮箱 / 用户名）；`type=cookie` 时必须为 `null`  |
| `type`     | string         | 账号类型：`4399` / `4399com` / `cookie` / `163Email` |
| `password` | string         | 密码或 cookie 凭证（`type=cookie` 时为序列化的 JSON 字符串）    |
| `id`       | integer        | 账号在本地列表中的唯一标识                                   |
| `token`    | string \| null | 登录成功后由服务端下发，未登录时为 `null`                        |
| `userId`   | string \| null | 登录成功后的用户 ID，未登录时为 `null`                        |

#### PageInfo（分页参数）

| 字段         | 类型      | 必填 | 说明            |
| ---------- | ------- | -- | ------------- |
| `offset`   | integer | 否  | 起始偏移量，默认 `0`  |
| `pageSize` | integer | 否  | 每页条数，默认由服务端决定 |

***

## 一、主页接口

### 1.1 获取主页基础信息

获取客户端主页展示所需的广告位信息。

- **请求方式**：`GET`
- **请求路径**：`/api/home`

#### 请求参数

无。

#### 响应示例

```json
{
  "ad1": {
    "name": "FaithX",
    "text": "涅槃科技旗下，我的世界盒子开端工具箱，总下载量 2w+ 热门工具箱。"
  },
  "ad2": {
    "name": "SpaceCL",
    "text": "涅槃科技旗下，自主可控的白端开端技术，无需繁琐操作，即可实现开端。"
  },
  "ad3": {
    "name": "官方信息",
    "text": "涅槃科技开源项目 Fantnel 完全脱离盒子。"
  }
}
```

#### 响应字段说明

> 本接口直接返回业务字段，未使用通用 `{code, msg, data}` 包装。

| 字段    | 类型     | 说明                              |
| ----- | ------ | ------------------------------- |
| `ad1` | object | 广告位 1，包含 `name`（名称）与 `text`（文案） |
| `ad2` | object | 广告位 2，结构同 `ad1`                 |
| `ad3` | object | 广告位 3（官方信息），结构同 `ad1`           |

***

## 二、游戏账号接口

### 2.1 获取游戏账号列表

获取本地已保存的全部游戏账号信息。

- **请求方式**：`GET`
- **请求路径**：`/api/gameaccount/get`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "name": "123",
      "account": "faithx_2173591",
      "type": "4399",
      "password": "123456",
      "id": 0,
      "token": null,
      "userId": null
    },
    {
      "name": "456",
      "account": "1770176945",
      "type": "cookie",
      "password": "{\"sauth_json\":\"{...}\"}",
      "id": 1,
      "token": "JNXkFXkkFGRsyOOO",
      "userId": "890146972"
    },
    {
      "name": "fengheng",
      "account": "fengheng1111@126.com",
      "type": "163Email",
      "password": "12345678",
      "id": 2,
      "token": null,
      "userId": null
    }
  ],
  "msg": "成功"
}
```

#### 响应字段说明

| 字段     | 类型                                     | 说明     |
| ------ | -------------------------------------- | ------ |
| `data` | array<[GameAccount](#gameaccount游戏账号)> | 游戏账号列表 |

> 说明：当 `type=cookie` 时，`password` 字段为多层转义的 JSON 字符串（包含 `sauth_json`、`sessionid`、`sdkuid` 等登录态信息），完整结构见原示例。

***

### 2.2 获取已登录成功的游戏账号

仅返回当前已成功登录（持有有效 `token`）的游戏账号。

- **请求方式**：`GET`
- **请求路径**：`/api/gameaccount/available`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "name": "456",
      "account": "1770176945",
      "type": "cookie",
      "password": "{\"sauth_json\":\"{...}\"}",
      "id": 1,
      "token": "JNXkFXkkFGRsyOOO",
      "userId": "890146972"
    }
  ],
  "msg": "成功"
}
```

#### 响应字段说明

| 字段     | 类型                                     | 说明                                 |
| ------ | -------------------------------------- | ---------------------------------- |
| `data` | array<[GameAccount](#gameaccount游戏账号)> | 已登录的账号列表（仅含 `token` 不为 `null` 的记录） |

***

### 2.3 登录指定账号

根据账号 ID 触发登录流程。

- **请求方式**：`GET`
- **请求路径**：`/api/gameaccount/select`

#### 请求参数

| 参数名  | 位置    | 类型      | 必填 | 说明      |
| ---- | ----- | ------- | -- | ------- |
| `id` | query | integer | 是  | 游戏账号 ID |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 2.4 设置优先账号

将指定账号标记为优先账号，用于后续启动游戏、设置皮肤等场景的默认账号。

- **请求方式**：`GET`
- **请求路径**：`/api/gameaccount/switch`

#### 请求参数

| 参数名  | 位置    | 类型      | 必填 | 说明      |
| ---- | ----- | ------- | -- | ------- |
| `id` | query | integer | 是  | 游戏账号 ID |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 2.5 获取优先账号信息

获取当前被设置为优先账号的游戏账号详情。

- **请求方式**：`GET`
- **请求路径**：`/api/gameaccount/current`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "name": "456",
    "account": "1770176945",
    "type": "cookie",
    "password": "{\"sauth_json\":\"{...}\"}",
    "id": 1,
    "token": "JNXkFXkkFGRsyOOO",
    "userId": "890146972"
  },
  "msg": "成功"
}
```

#### 响应字段说明

| 字段     | 类型                              | 说明                   |
| ------ | ------------------------------- | -------------------- |
| `data` | [GameAccount](#gameaccount游戏账号) | 当前优先账号；若未设置则为 `null` |

***

### 2.6 删除游戏账号

根据账号 ID 删除本地保存的游戏账号。

- **请求方式**：`GET`
- **请求路径**：`/api/gameaccount/delete`

#### 请求参数

| 参数名  | 位置    | 类型      | 必填 | 说明      |
| ---- | ----- | ------- | -- | ------- |
| `id` | query | integer | 是  | 游戏账号 ID |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 2.7 添加游戏账号

新增一个游戏账号到本地账号列表。

- **请求方式**：`POST`
- **请求路径**：`/api/gameaccount/save`

#### 业务约束

- 当 `type=cookie` 时，`account` 字段必须为 `null`。

#### 请求体（Request Body）

| 字段         | 类型             | 必填 | 说明                                               |
| ---------- | -------------- | -- | ------------------------------------------------ |
| `name`     | string         | 是  | 账号别名                                             |
| `account`  | string \| null | 是  | 账号主体（`type=cookie` 时为 `null`）                    |
| `type`     | string         | 是  | 账号类型（`4399` / `4399com` / `cookie` / `163Email`） |
| `password` | string         | 是  | 密码或 cookie 凭证                                    |

#### 请求示例

```json
{
  "name": "qqq",
  "account": "www",
  "type": "4399com",
  "password": "eee"
}
```

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 2.8 更新游戏账号

更新已存在的游戏账号信息。

- **请求方式**：`POST`
- **请求路径**：`/api/gameaccount/update`

#### 请求体（Request Body）

| 字段         | 类型             | 必填 | 说明                     |
| ---------- | -------------- | -- | ---------------------- |
| `id`       | integer        | 是  | 待更新的账号 ID              |
| `name`     | string         | 是  | 账号别名                   |
| `account`  | string \| null | 是  | 账号主体                   |
| `type`     | string         | 是  | 账号类型                   |
| `password` | string         | 是  | 密码或 cookie 凭证          |
| `token`    | string \| null | 否  | 登录 token，更新时通常置 `null` |
| `userId`   | string \| null | 否  | 用户 ID，更新时通常置 `null`    |

#### 请求示例

```json
{
  "name": "qqq",
  "account": "www",
  "type": "4399com",
  "password": "eee",
  "id": 5,
  "token": null,
  "userId": null
}
```

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 2.9 自动验证并登录指定账号

自动完成验证码识别与登录流程。

- **请求方式**：`POST`
- **请求路径**：`/api/gameaccount/autoLogin`

#### 请求体（Request Body）

| 字段         | 类型      | 必填 | 说明      |
| ---------- | ------- | -- | ------- |
| `id`       | integer | 是  | 游戏账号 ID |
| `type`     | string  | 是  | 账号类型    |
| `account`  | string  | 是  | 账号主体    |
| `password` | string  | 是  | 账号密码    |

#### 请求示例

```json
{
  "id": 1,
  "type": "4399",
  "account": "1770176945",
  "password": "123456"
}
```

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 2.10 切换账号（未登录自动登录）

切换当前账号，若目标账号未登录则自动触发登录流程。

- **请求方式**：`POST`
- **请求路径**：`/api/gameaccount/autoswitch`

#### 请求体（Request Body）

| 字段         | 类型      | 必填 | 说明      |
| ---------- | ------- | -- | ------- |
| `id`       | integer | 是  | 游戏账号 ID |
| `type`     | string  | 是  | 账号类型    |
| `account`  | string  | 是  | 账号主体    |
| `password` | string  | 是  | 账号密码    |

#### 请求示例

```json
{
  "id": 1,
  "type": "4399",
  "account": "1770176945",
  "password": "123456"
}
```

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 2.11 随机登录游戏账号

从已保存账号中随机选取一个进行登录。

- **请求方式**：`POST`
- **请求路径**：`/api/gameaccount/random`

#### 请求体（Request Body）

请求体内容为前端验证码组件 `captchaObj.getValidate()` 的返回结果，结构由验证码组件决定。

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 2.12 获取 4399 登录验证码图片

当账号 `type=4399` 时，获取登录所需的验证码图片。

- **请求方式**：`GET`
- **请求路径**：`/api/gameaccount/captcha4399`

#### 请求参数

无。

#### 响应

直接返回图片二进制流（`Content-Type: image/*`），非 JSON 格式。

***

### 2.13 自动获取 4399 验证码内容

自动识别 4399 登录验证码并返回识别结果文本。

- **请求方式**：`GET`
- **请求路径**：`/api/gameaccount/captcha4399/content`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": "ABCD",
  "msg": "成功"
}
```

#### 响应字段说明

| 字段     | 类型     | 说明        |
| ------ | ------ | --------- |
| `data` | string | 验证码识别结果文本 |

***

### 2.14 提交 4399 验证码内容

提交用户输入或自动识别的验证码内容以完成 4399 登录。

- **请求方式**：`POST`
- **请求路径**：`/api/gameaccount/captcha4399/verify`

#### 请求体（Request Body）

| 字段        | 类型      | 必填 | 说明      |
| --------- | ------- | -- | ------- |
| `id`      | integer | 是  | 游戏账号 ID |
| `captcha` | string  | 是  | 验证码内容   |

#### 请求示例

```json
{
  "id": 1,
  "captcha": "ABCD"
}
```

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

## 三、网络服务器接口

### 3.1 获取网络服务器列表

分页获取网络服务器（NetServer）列表。

- **请求方式**：`GET`
- **请求路径**：`/api/gameserver/get`

#### 请求参数

| 参数名        | 位置    | 类型      | 必填 | 默认值   | 说明                       |
| ---------- | ----- | ------- | -- | ----- | ------------------------ |
| `offset`   | query | integer | 否  | `0`   | 起始偏移量                    |
| `pageSize` | query | integer | 否  | 服务端默认 | 每页条数                     |
| `version`  | query | string  | 否  | -     | 游戏版本过滤，如 `1.12.2`、`1.20` |

#### 请求示例

```http
GET {baseUrl}/api/gameserver/get?offset=0&pageSize=2&version=1.12.2
GET {baseUrl}/api/gameserver/get?offset=0&pageSize=2
```

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "entity_id": "77140593557373952",
      "brief_summary": "梦世界，老牌服务器。\n涵盖各类经典玩法，数种小游戏，生存，岛屿应有尽有。",
      "name": "梦世界",
      "online_count": "2",
      "version": "1.18",
      "title_image_url": "http://x19.fp.ps.netease.com/file/596625295e60274478206388wvOuaExF"
    },
    {
      "entity_id": "4661334467366178884",
      "brief_summary": "布吉岛是手游经典服务器，曾多次获取NetEase年度服务器奖项。主打起床战争、空岛战争等小游戏玩法~",
      "name": "布吉岛·新玩法上线",
      "online_count": "20991",
      "version": "1.20",
      "title_image_url": "https://x19.fp.ps.netease.com/file/6454d6c4883c7778f23cac4eu2egkQUX04"
    }
  ],
  "msg": "成功"
}
```

#### 响应字段说明

| 字段     | 类型                       | 说明        |
| ------ | ------------------------ | --------- |
| `data` | array\<NetServerSummary> | 网络服务器摘要列表 |

**NetServerSummary 结构：**

| 字段                | 类型     | 说明               |
| ----------------- | ------ | ---------------- |
| `entity_id`       | string | 服务器唯一标识          |
| `name`            | string | 服务器名称            |
| `brief_summary`   | string | 简介文本（可含 `\n` 换行） |
| `online_count`    | string | 在线人数（字符串形式）      |
| `version`         | string | 服务器游戏版本          |
| `title_image_url` | string | 封面图 URL          |

***

### 3.2 获取网络服务器详细信息

根据服务器 ID 获取网络服务器的完整信息，包括富文本描述与图片列表。

- **请求方式**：`GET`
- **请求路径**：`/api/gameserver/id`

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明                |
| ---- | ----- | ------ | -- | ----------------- |
| `id` | query | string | 是  | 网络服务器 `entity_id` |

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "id": "77140593557373952",
    "name": "梦世界",
    "author": "千飞夏",
    "createdAt": "2017-07-12",
    "gameVersion": "1.18",
    "address": "china-pc.i5mc.com",
    "fullDescription": "<p><strong class=\"ql-size-huge\">梦世界</strong></p>...",
    "brief_image_urls": [
      "http://x19.fp.ps.netease.com/file/596625295e60274478206388wvOuaExF",
      "http://x19.fp.ps.netease.com/file/5966252b5e6027447820638ck5AWEIUQ",
      "http://x19.fp.ps.netease.com/file/5966252e143cfab8595f0847QyjREgDQ",
      "http://x19.fp.ps.netease.com/file/596625817f9d2af0e99a12948YXd6RTJ",
      "http://x19.fp.ps.netease.com/file/5966258496dee47d2d5917c6PC4cwbym"
    ]
  },
  "msg": "成功"
}
```

#### 响应字段说明

**NetServerDetail 结构：**

| 字段                 | 类型             | 说明                         |
| ------------------ | -------------- | -------------------------- |
| `id`               | string         | 服务器唯一标识                    |
| `name`             | string         | 服务器名称                      |
| `author`           | string         | 作者                         |
| `createdAt`        | string         | 创建日期（`YYYY-MM-DD`）         |
| `gameVersion`      | string         | 游戏版本                       |
| `address`          | string         | 服务器连接地址                    |
| `fullDescription`  | string         | 富文本描述（HTML，原始为 Unicode 转义） |
| `brief_image_urls` | array\<string> | 详情图片 URL 列表                |

***

### 3.3 获取用户在网络服务器上的信息

获取当前用户在某网络服务器下的已登录账号与角色信息。

- **请求方式**：`GET`
- **请求路径**：`/api/gameserver/getlaunch`

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明                |
| ---- | ----- | ------ | -- | ----------------- |
| `id` | query | string | 是  | 网络服务器 `entity_id` |

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "accounts": [
      {
        "name": "456",
        "account": "1770176945",
        "type": "cookie",
        "password": "{\"sauth_json\":\"{...}\"}",
        "id": 1,
        "token": "JNXkFXkkFGRsyOOO",
        "userId": "890146972"
      }
    ],
    "games": [
      {
        "game_id": "77140593557373952",
        "game_type": 2,
        "user_id": "890146972",
        "name": "浅薄的石斧劈00",
        "create_time": 1770227072,
        "expire_time": 0
      }
    ]
  },
  "msg": "成功"
}
```

#### 响应字段说明

| 字段              | 类型                                     | 说明                                   |
| --------------- | -------------------------------------- | ------------------------------------ |
| `data.accounts` | array<[GameAccount](#gameaccount游戏账号)> | 当前已登录的游戏账号列表                         |
| `data.games`    | array\<NetServerRole>                  | 优先账号在该服务器下的角色信息；切换优先账号会导致 `games` 改变 |

**NetServerRole 结构：**

| 字段            | 类型      | 说明                            |
| ------------- | ------- | ----------------------------- |
| `game_id`     | string  | 所属服务器 ID                      |
| `game_type`   | integer | 游戏类型代码（如 `2` 代表网络服务器）         |
| `user_id`     | string  | 用户 ID                         |
| `name`        | string  | 角色名称                          |
| `create_time` | integer | 角色创建时间（Unix 时间戳，秒）            |
| `expire_time` | integer | 角色过期时间（Unix 时间戳，秒；`0` 表示永不过期） |

***

### 3.4 启动代理（网络/租赁服务器）

为指定服务器启动代理拦截器，返回本地代理监听地址与转发信息。

- **请求方式**：`GET`
- **请求路径**：`/api/gameserver/launch`

#### 请求参数

| 参数名    | 位置    | 类型     | 必填 | 说明                                  |
| ------ | ----- | ------ | -- | ----------------------------------- |
| `id`   | query | string | 是  | 网络/租赁服务器 ID                         |
| `name` | query | string | 是  | 角色名称                                |
| `mode` | query | string | 是  | 服务器类型：`net`（网络服务器）/ `rental`（租赁服务器） |

#### 响应示例

```json
{
  "data": {
    "interceptor": {
      "identifier": "a0c11a7b-0c8f-41a0-8b60-cb0fc43565c9",
      "localAddress": "10.52.8.35",
      "localPort": 25565,
      "nickName": "我喜欢你呀嗡嗡嗡",
      "forwardAddress": "pc.bjd-mc.com",
      "forwardPort": 25565,
      "serverName": "布吉岛·新玩法上线",
      "serverVersion": "1.20"
    },
    "id": 1,
    "userId": "861518622",
    "userToken": "0jtTjwmq5LXHQ7Ds",
    "serverId": "4661334467366178884"
  },
  "code": 1,
  "msg": "成功"
}
```

#### 响应字段说明

| 字段                                | 类型      | 说明            |
| --------------------------------- | ------- | ------------- |
| `data.interceptor`                | object  | 代理拦截器信息       |
| `data.interceptor.identifier`     | string  | 拦截器唯一标识（UUID） |
| `data.interceptor.localAddress`   | string  | 本地监听地址        |
| `data.interceptor.localPort`      | integer | 本地监听端口        |
| `data.interceptor.nickName`       | string  | 角色昵称          |
| `data.interceptor.forwardAddress` | string  | 转发目标地址        |
| `data.interceptor.forwardPort`    | integer | 转发目标端口        |
| `data.interceptor.serverName`     | string  | 目标服务器名称       |
| `data.interceptor.serverVersion`  | string  | 目标服务器版本       |
| `data.id`                         | integer | 代理任务 ID       |
| `data.userId`                     | string  | 用户 ID         |
| `data.userToken`                  | string  | 用户 token      |
| `data.serverId`                   | string  | 服务器 ID        |

***

### 3.5 添加网络服务器角色名称

为指定网络服务器创建新的角色名称。

- **请求方式**：`POST`
- **请求路径**：`/api/gameserver/createname`

#### 请求体（Request Body）

| 字段     | 类型     | 必填 | 说明       |
| ------ | ------ | -- | -------- |
| `id`   | string | 是  | 网络服务器 ID |
| `name` | string | 是  | 角色名称     |

#### 请求示例

```json
{
  "id": "4627800895398370636",
  "name": "活泼的南瓜灯26"
}
```

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

## 四、租赁服务器接口

### 4.1 获取租赁服务器列表

分页获取租赁服务器（RentalServer）列表。

- **请求方式**：`GET`
- **请求路径**：`/api/gamerental/get`

#### 请求参数

| 参数名        | 位置    | 类型      | 必填 | 说明           |
| ---------- | ----- | ------- | -- | ------------ |
| `offset`   | query | integer | 否  | 起始偏移量，默认 `0` |
| `pageSize` | query | integer | 否  | 每页条数         |

#### 请求示例

```http
GET {baseUrl}/api/gamerental/get?offset=0&pageSize=2
```

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "entity_id": "4637692280112221539",
      "brief_summary": "交流君106208623，红石|菜单|抽奖|领地|建筑",
      "mc_version": "spigot-1.12.2-release",
      "capacity": 10,
      "player_count": 7,
      "image_url": "https://x19.fp.ps.netease.com/file/66f01129a00353703239105bVAFvPPOY05",
      "server_type": "vmware",
      "server_name": "少杰亚的服务器"
    },
    {
      "entity_id": "4678904948272602034",
      "brief_summary": "氪命空岛丨招RPG策划丨高难度空岛丨最全面空岛体系",
      "mc_version": "1.12.2",
      "capacity": 10,
      "player_count": 0,
      "image_url": "https://x19.fp.ps.netease.com/file/67f409b2018d7bd5cfa0bc1fQ9OtQAyV06",
      "server_type": "docker",
      "server_name": "燚龖的服务器"
    }
  ],
  "msg": "成功"
}
```

#### 响应字段说明

**RentalServerSummary 结构：**

| 字段              | 类型      | 说明                               |
| --------------- | ------- | -------------------------------- |
| `entity_id`     | string  | 租赁服务器唯一标识                        |
| `server_name`   | string  | 服务器名称                            |
| `brief_summary` | string  | 服务器简介                            |
| `mc_version`    | string  | MC 版本（如 `spigot-1.12.2-release`） |
| `capacity`      | integer | 服务器容量上限                          |
| `player_count`  | integer | 当前在线人数                           |
| `image_url`     | string  | 封面图 URL                          |
| `server_type`   | string  | 服务器类型：`vmware` / `docker` 等      |

***

### 4.2 获取租赁服务器详细信息

根据服务器 ID 获取租赁服务器的完整信息。

- **请求方式**：`GET`
- **请求路径**：`/api/gamerental/id`

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明                |
| ---- | ----- | ------ | -- | ----------------- |
| `id` | query | string | 是  | 租赁服务器 `entity_id` |

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "id": "4637692280112221539",
    "name": "少杰亚的服务器",
    "mc_version": "spigot-1.12.2-release",
    "image_url": "https://x19.fp.ps.netease.com/file/66f01129a00353703239105bVAFvPPOY05",
    "player_count": 7,
    "capacity": 10,
    "brief_summary": "交流君106208623，红石|菜单|抽奖|领地|建筑",
    "address": "42.186.214.219:15732",
    "server_type": "vmware"
  },
  "msg": "成功"
}
```

#### 响应字段说明

**RentalServerDetail 结构：**

| 字段              | 类型      | 说明              |
| --------------- | ------- | --------------- |
| `id`            | string  | 服务器唯一标识         |
| `name`          | string  | 服务器名称           |
| `mc_version`    | string  | MC 版本           |
| `image_url`     | string  | 封面图 URL         |
| `player_count`  | integer | 当前在线人数          |
| `capacity`      | integer | 容量上限            |
| `brief_summary` | string  | 简介              |
| `address`       | string  | 连接地址（`IP:Port`） |
| `server_type`   | string  | 服务器类型           |

***

### 4.3 租赁服务器排序

对租赁服务器列表执行排序操作。

- **请求方式**：`GET`
- **请求路径**：`/api/gamerental/sort`

#### 请求参数

无（具体排序规则由服务端决定）。

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 4.4 获取用户在租赁服务器上的信息

获取当前用户在某租赁服务器下的已登录账号与角色信息。

- **请求方式**：`GET`
- **请求路径**：`/api/gamerental/getlaunch`

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明                |
| ---- | ----- | ------ | -- | ----------------- |
| `id` | query | string | 是  | 租赁服务器 `entity_id` |

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "accounts": [
      {
        "name": "456",
        "account": "1770176945",
        "type": "cookie",
        "password": "{\"sauth_json\":\"{...}\"}",
        "id": 1,
        "token": "JNXkFXkkFGRsyOOO",
        "userId": "890146972"
      }
    ],
    "games": [
      {
        "entity_id": "52738643",
        "server_id": "4637692280112221539",
        "user_id": "890146972",
        "name": "QJPcJsysdDZH",
        "create_ts": 0,
        "delete_ts": 0,
        "is_online": false
      }
    ]
  },
  "msg": "成功"
}
```

#### 响应字段说明

| 字段              | 类型                                     | 说明              |
| --------------- | -------------------------------------- | --------------- |
| `data.accounts` | array<[GameAccount](#gameaccount游戏账号)> | 当前已登录的游戏账号列表    |
| `data.games`    | array\<RentalServerRole>               | 优先账号在该租赁服下的角色信息 |

**RentalServerRole 结构：**

| 字段          | 类型      | 说明               |
| ----------- | ------- | ---------------- |
| `entity_id` | string  | 角色唯一标识           |
| `server_id` | string  | 所属租赁服 ID         |
| `user_id`   | string  | 用户 ID            |
| `name`      | string  | 角色名称             |
| `create_ts` | integer | 创建时间戳（`0` 表示未记录） |
| `delete_ts` | integer | 删除时间戳（`0` 表示未删除） |
| `is_online` | boolean | 是否在线             |

***

### 4.5 添加租赁服务器角色名称

为指定租赁服务器创建新的角色名称。

- **请求方式**：`POST`
- **请求路径**：`/api/gamerental/createname`

#### 请求体（Request Body）

| 字段     | 类型     | 必填 | 说明       |
| ------ | ------ | -- | -------- |
| `id`   | string | 是  | 租赁服务器 ID |
| `name` | string | 是  | 角色名称     |

#### 请求示例

```json
{
  "id": "4637692280112221539",
  "name": "活泼瓜灯26"
}
```

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

## 五、游戏皮肤接口

### 5.1 获取游戏皮肤列表

分页获取游戏皮肤列表。

- **请求方式**：`GET`
- **请求路径**：`/api/gameskin/get`

#### 请求参数

| 参数名        | 位置    | 类型      | 必填 | 说明           |
| ---------- | ----- | ------- | -- | ------------ |
| `offset`   | query | integer | 否  | 起始偏移量，默认 `0` |
| `pageSize` | query | integer | 否  | 每页条数         |

#### 请求示例

```http
GET {baseUrl}/api/gameskin/get?offset=0&pageSize=2
```

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "entity_id": "4622719213331109643",
      "name": "Miku",
      "developer_name": "DC",
      "brief_summary": "非常可爱的初音",
      "publish_time": 1525843010,
      "download_num": 1865220,
      "like_num": 77587,
      "title_image_url": "https://x19.fp.ps.netease.com/file/5aed46fe6f0494e036da50b8h2ggGEiM"
    },
    {
      "entity_id": "4643725081589755560",
      "name": "Dream",
      "developer_name": "七栀",
      "brief_summary": "一只可爱的dream",
      "publish_time": 1606731247,
      "download_num": 1696990,
      "like_num": 68109,
      "title_image_url": "https://x19.fp.ps.netease.com/file/5fc3252196dee46b58ce467axcTPqqKt02"
    }
  ],
  "msg": "成功"
}
```

#### 响应字段说明

**SkinSummary 结构：**

| 字段                | 类型      | 说明               |
| ----------------- | ------- | ---------------- |
| `entity_id`       | string  | 皮肤唯一标识           |
| `name`            | string  | 皮肤名称             |
| `developer_name`  | string  | 开发者名称            |
| `brief_summary`   | string  | 皮肤简介             |
| `publish_time`    | integer | 发布时间（Unix 时间戳，秒） |
| `download_num`    | integer | 下载次数             |
| `like_num`        | integer | 点赞数              |
| `title_image_url` | string  | 封面图 URL          |

***

### 5.2 根据名称搜索游戏皮肤

按皮肤名称关键词搜索皮肤列表（与 5.1 共用路径，通过是否携带 `name` 参数区分）。

- **请求方式**：`GET`
- **请求路径**：`/api/gameskin/get`

#### 请求参数

| 参数名        | 位置    | 类型      | 必填 | 说明           |
| ---------- | ----- | ------- | -- | ------------ |
| `name`     | query | string  | 是  | 皮肤名称关键词      |
| `offset`   | query | integer | 否  | 起始偏移量，默认 `0` |
| `pageSize` | query | integer | 否  | 每页条数         |

#### 请求示例

```http
GET {baseUrl}/api/gameskin/get?name=非常可爱&offset=0&pageSize=10
```

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "entity_id": "4622719213331109643",
      "name": "Miku",
      "developer_name": "DC",
      "brief_summary": "非常可爱的初音",
      "publish_time": 1525843010,
      "download_num": 0,
      "like_num": 0,
      "title_image_url": "https://x19.fp.ps.netease.com/file/5aed46fe6f0494e036da50b8h2ggGEiM"
    }
  ],
  "msg": "成功"
}
```

#### 响应字段说明

同 [5.1 响应字段说明](#响应字段说明-4)。

***

### 5.3 获取皮肤详细信息

根据皮肤 ID 获取皮肤的详细信息。

- **请求方式**：`GET`
- **请求路径**：`/api/gameskin/detail`

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明             |
| ---- | ----- | ------ | -- | -------------- |
| `id` | query | string | 是  | 皮肤 `entity_id` |

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "entity_id": "4622719213331109643",
    "brief_summary": "非常可爱的初音",
    "name": "Miku",
    "title_image_url": "https://x19.fp.ps.netease.com/file/5aed46fe6f0494e036da50b8h2ggGEiM",
    "like_num": 77587,
    "developer_name": "DC",
    "publish_time": "2018-05-09",
    "download_num": 1865220
  },
  "msg": "成功"
}
```

#### 响应字段说明

**SkinDetail 结构：**

| 字段                | 类型      | 说明                          |
| ----------------- | ------- | --------------------------- |
| `entity_id`       | string  | 皮肤唯一标识                      |
| `name`            | string  | 皮肤名称                        |
| `developer_name`  | string  | 开发者名称                       |
| `brief_summary`   | string  | 皮肤简介                        |
| `title_image_url` | string  | 封面图 URL                     |
| `publish_time`    | string  | 发布日期（`YYYY-MM-DD`，注意此处为字符串） |
| `download_num`    | integer | 下载次数                        |
| `like_num`        | integer | 点赞数                         |

***

### 5.4 设置优先账号的游戏皮肤

将指定皮肤应用到当前优先账号。

- **请求方式**：`GET`
- **请求路径**：`/api/gameskin/set`

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明             |
| ---- | ----- | ------ | -- | -------------- |
| `id` | query | string | 是  | 皮肤 `entity_id` |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

## 六、游戏启动接口

### 6.1 启动游戏

启动指定服务器的游戏客户端（需先完成代理启动）。

- **请求方式**：`GET`
- **请求路径**：`/api/gamelaunch/launch`

#### 请求参数

| 参数名    | 位置    | 类型     | 必填 | 说明                     |
| ------ | ----- | ------ | -- | ---------------------- |
| `id`   | query | string | 是  | 网络/租赁服务器 ID            |
| `name` | query | string | 是  | 角色名称                   |
| `mode` | query | string | 是  | 服务器类型：`net` / `rental` |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 6.2 获取已启动的游戏信息

获取当前已启动的全部游戏实例信息。

- **请求方式**：`GET`
- **请求路径**：`/api/gamelaunch/get`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "id": 1,
      "game_name": "梦世界",
      "game_id": "77140593557373952",
      "role_name": "谨慎的僵尸村2",
      "client_type": 1,
      "game_type": 2,
      "account": {
        "userId": "861518622"
      },
      "game_version_id": 1018000,
      "game_version": "1.18",
      "server_ip": "china-pc.i5mc.com",
      "server_port": 25565,
      "load_core_mods": true
    }
  ],
  "msg": "成功"
}
```

#### 响应字段说明

**GameInstance 结构：**

| 字段                | 类型      | 说明                             |
| ----------------- | ------- | ------------------------------ |
| `id`              | integer | 游戏实例 ID（用于关闭游戏）                |
| `game_name`       | string  | 游戏名称                           |
| `game_id`         | string  | 游戏/服务器 ID                      |
| `role_name`       | string  | 角色名称                           |
| `client_type`     | integer | 客户端类型代码                        |
| `game_type`       | integer | 游戏类型代码（如 `2` 代表网络服务器）          |
| `account`         | object  | 账号信息，含 `userId`                |
| `account.userId`  | string  | 用户 ID                          |
| `game_version_id` | integer | 游戏版本 ID（如 `1018000` 对应 `1.18`） |
| `game_version`    | string  | 游戏版本号                          |
| `server_ip`       | string  | 服务器 IP                         |
| `server_port`     | integer | 服务器端口                          |
| `load_core_mods`  | boolean | 是否加载核心 mod                     |

***

### 6.3 关闭指定游戏

根据游戏实例 ID 关闭已启动的游戏。

- **请求方式**：`GET`
- **请求路径**：`/api/gamelaunch/close`

#### 请求参数

| 参数名  | 位置    | 类型      | 必填 | 说明                                         |
| ---- | ----- | ------- | -- | ------------------------------------------ |
| `id` | query | integer | 是  | 游戏实例 ID（[GameInstance.id](#62-获取已启动的游戏信息)） |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

## 七、代理服务接口

### 7.1 获取已启动的代理信息

获取当前已启动的全部代理实例信息。

- **请求方式**：`GET`
- **请求路径**：`/api/server/get`

#### 请求参数

无。

#### 响应示例

```json
{
  "data": {
    "proxies": [
      {
        "is_rental": false,
        "nick_name": "我喜欢你呀嗡嗡嗡",
        "local_port": 25565,
        "local_address": "localhost",
        "server_name": "布吉岛·新玩法上线",
        "id": 1
      }
    ]
  },
  "code": 1,
  "msg": "成功"
}
```

#### 响应字段说明

**ProxyInstance 结构：**

| 字段              | 类型      | 说明                                 |
| --------------- | ------- | ---------------------------------- |
| `id`            | integer | 代理实例 ID（用于关闭代理）                    |
| `is_rental`     | boolean | 是否为租赁服代理（`true` 租赁服 / `false` 网络服） |
| `nick_name`     | string  | 角色昵称                               |
| `local_address` | string  | 本地监听地址                             |
| `local_port`    | integer | 本地监听端口                             |
| `server_name`   | string  | 目标服务器名称                            |

***

### 7.2 关闭指定代理

根据代理实例 ID 关闭已启动的代理。

- **请求方式**：`GET`
- **请求路径**：`/api/server/close`

#### 请求参数

| 参数名  | 位置    | 类型      | 必填 | 说明                                          |
| ---- | ----- | ------- | -- | ------------------------------------------- |
| `id` | query | integer | 是  | 代理实例 ID（[ProxyInstance.id](#71-获取已启动的代理信息)） |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

## 八、代理插件接口

### 8.1 获取已安装的代理插件

获取本地已安装的全部代理插件及其启用状态。

- **请求方式**：`GET`
- **请求路径**：`/api/plugins/get`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "id": "36D701B3-6E98-3E92-AF53-C4EC327B3A71",
      "name": "Base1200",
      "version": "1.4.6",
      "author": "DevCodexus",
      "status": "1",
      "path": "C:\\Users\\fengh\\Desktop\\w\\w\\Fantnel呢\\fantnel\\plugins\\Base1200 [1.4.6].dll"
    },
    {
      "id": "F110DA9F-F0CB-F926-C72C-FEAC7FCF3601",
      "name": "Heypixel Protocol",
      "version": "2.3.0",
      "author": "DevCodexus",
      "status": "1",
      "path": "C:\\Users\\fengh\\Desktop\\w\\w\\Fantnel呢\\fantnel\\plugins\\Heypixel Protocol [2.3.0].dll"
    }
  ],
  "msg": "成功"
}
```

#### 响应字段说明

**InstalledPlugin 结构：**

| 字段        | 类型     | 说明                         |
| --------- | ------ | -------------------------- |
| `id`      | string | 插件唯一标识（GUID，大写）            |
| `name`    | string | 插件名称                       |
| `version` | string | 插件版本                       |
| `author`  | string | 作者                         |
| `status`  | string | 启用状态：`"1"` 已开启 / `"0"` 未开启 |
| `path`    | string | 插件文件绝对路径                   |

***

### 8.2 切换代理插件状态

切换指定插件的启用状态（`1 → 0` 或 `0 → 1`）。

- **请求方式**：`GET`
- **请求路径**：`/api/plugins/toggle`

#### 业务规则

- 当 `status == 1` 时，调用后变为 `0`（关闭）。
- 当 `status == 0` 时，调用后变为 `1`（开启）。

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明    |
| ---- | ----- | ------ | -- | ----- |
| `id` | query | string | 是  | 插件 ID |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 8.3 删除代理插件

根据插件 ID 删除已安装的代理插件。

- **请求方式**：`GET`
- **请求路径**：`/api/plugins/delete`

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明    |
| ---- | ----- | ------ | -- | ----- |
| `id` | query | string | 是  | 插件 ID |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 8.4 获取服务器可安装插件

根据网络服务器 ID 与游戏版本，返回该服务器支持的可安装插件列表（分为依赖插件与基础插件两组）。

- **请求方式**：`GET`
- **请求路径**：`/api/plugins/dependence`

#### 请求参数

| 参数名       | 位置    | 类型     | 必填 | 说明                  |
| --------- | ----- | ------ | -- | ------------------- |
| `id`      | query | string | 是  | 网络服务器 ID            |
| `version` | query | string | 是  | 网络服务器游戏版本（如 `1.20`） |

#### 请求示例

```http
GET {baseUrl}/api/plugins/dependence?id=4661334467366178884&version=1.20
```

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "mode": "dependence",
      "data": [
        {
          "name": "Heypixel Protocol",
          "id": "f110da9f-f0cb-f926-c72c-feac7fcf3601"
        }
      ]
    },
    {
      "mode": "base",
      "data": [
        {
          "name": "Base1200",
          "id": "36d701b3-6e98-3e92-af53-c4ec327b3a71"
        }
      ]
    }
  ],
  "msg": "成功"
}
```

#### 响应字段说明

| 字段                   | 类型                  | 说明                                    |
| -------------------- | ------------------- | ------------------------------------- |
| `data`               | array\<PluginGroup> | 插件分组列表                                |
| `data[].mode`        | string              | 分组类型：`dependence`（依赖插件）/ `base`（基础插件） |
| `data[].data`        | array\<PluginRef>   | 该分组下的插件列表                             |
| `data[].data[].id`   | string              | 插件 ID（GUID，小写）                        |
| `data[].data[].name` | string              | 插件名称                                  |

***

## 九、插件商城接口

### 9.1 获取代理插件商城列表

获取插件商城中可下载的插件列表。

- **请求方式**：`GET`
- **请求路径**：`/api/pluginstore/get`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": [
    {
      "id": "f110da9f-f0cb-f926-c72c-feac7fcf3601",
      "name": "Heypixel Protocol",
      "shortDescription": "A lightweight protocol plugin for Heypixel, enabling seamless compatibility and optimized performance.",
      "publisher": "DevCodexus",
      "downloadCount": 35799
    },
    {
      "id": "6eef0c4a-74a7-a5e7-37c1-fb334907a1af",
      "name": "HYT Protocol",
      "shortDescription": "Help you access the HYT server",
      "publisher": "DevCodexus",
      "downloadCount": 14372
    }
  ],
  "msg": "成功"
}
```

> 说明：以上为示例数据，实际返回的列表会更长，此处省略。

#### 响应字段说明

**StorePluginSummary 结构：**

| 字段                 | 类型      | 说明             |
| ------------------ | ------- | -------------- |
| `id`               | string  | 插件 ID（GUID，小写） |
| `name`             | string  | 插件名称           |
| `shortDescription` | string  | 简短描述           |
| `publisher`        | string  | 发布者            |
| `downloadCount`    | integer | 累计下载次数         |

***

### 9.2 获取代理插件详细信息

根据插件 ID 获取商城插件的完整信息，包括富文本详情、Logo、依赖等。

- **请求方式**：`GET`
- **请求路径**：`/api/pluginstore/detail`

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明    |
| ---- | ----- | ------ | -- | ----- |
| `id` | query | string | 是  | 插件 ID |

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "detailDescription": "<div class=\"text-left\">...</div>",
    "downloadCount": 35799,
    "id": "f110da9f-f0cb-f926-c72c-feac7fcf3601",
    "logoUrl": "http://110.42.70.32:23148/fantnel/codexus/logo/f110da9f-f0cb-f926-c72c-feac7fcf3601.svg",
    "name": "Heypixel Protocol",
    "publishDate": "2025-03-20",
    "publisher": "DevCodexus",
    "shortDescription": "A lightweight protocol plugin for Heypixel, enabling seamless compatibility and optimized performance.",
    "version": "2.3.0",
    "dependencies": [
      {
        "id": "36d701b3-6e98-3e92-af53-c4ec327b3a71",
        "name": "Base1200"
      }
    ]
  },
  "msg": "成功"
}
```

#### 响应字段说明

**StorePluginDetail 结构：**

| 字段                    | 类型                | 说明                           |
| --------------------- | ----------------- | ---------------------------- |
| `id`                  | string            | 插件 ID                        |
| `name`                | string            | 插件名称                         |
| `version`             | string            | 插件版本                         |
| `publisher`           | string            | 发布者                          |
| `publishDate`         | string            | 发布日期（`YYYY-MM-DD`）           |
| `shortDescription`    | string            | 简短描述                         |
| `detailDescription`   | string            | 富文本详情描述（HTML，原始为 Unicode 转义） |
| `logoUrl`             | string            | Logo 图片 URL                  |
| `downloadCount`       | integer           | 累计下载次数                       |
| `dependencies`        | array\<PluginRef> | 依赖的其他插件列表                    |
| `dependencies[].id`   | string            | 依赖插件 ID                      |
| `dependencies[].name` | string            | 依赖插件名称                       |

***

### 9.3 安装代理插件

从商城安装指定插件到本地。

- **请求方式**：`GET`
- **请求路径**：`/api/pluginstore/install`

#### 请求参数

| 参数名  | 位置    | 类型     | 必填 | 说明    |
| ---- | ----- | ------ | -- | ----- |
| `id` | query | string | 是  | 插件 ID |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

## 十、主题接口

### 10.1 获取当前主题

获取当前应用的主题名称。

- **请求方式**：`GET`
- **请求路径**：`/api/theme`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": "default",
  "msg": "成功"
}
```

#### 响应字段说明

| 字段     | 类型     | 说明                  |
| ------ | ------ | ------------------- |
| `data` | string | 当前主题名称（如 `default`） |

***

### 10.2 设置主题名称

按名称切换到已注册的主题。

- **请求方式**：`GET`
- **请求路径**：`/api/theme/set`

#### 请求参数

| 参数名    | 位置    | 类型     | 必填 | 说明   |
| ------ | ----- | ------ | -- | ---- |
| `name` | query | string | 是  | 主题名称 |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 10.3 切换主题（上传主题文件）

通过上传主题文件内容来切换主题。

- **请求方式**：`POST`
- **请求路径**：`/api/theme/switch`

#### 请求体（Request Body）

请求体为主题文件的内容（具体格式由主题文件规范决定，非 JSON）。

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

## 十一、涅槃账号接口

### 11.1 登录涅槃账号

使用账号密码登录涅槃科技账号。

- **请求方式**：`GET`
- **请求路径**：`/api/nirvana/login`

#### 请求参数

| 参数名        | 位置    | 类型     | 必填 | 说明   |
| ---------- | ----- | ------ | -- | ---- |
| `account`  | query | string | 是  | 涅槃账号 |
| `password` | query | string | 是  | 账号密码 |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 11.2 获取涅槃账号信息

获取当前已登录的涅槃账号信息。

- **请求方式**：`GET`
- **请求路径**：`/api/nirvana/account/get`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "days": 34,
    "hideAccount": false,
    "account": "fengheng1314"
  },
  "msg": "成功"
}
```

#### 响应字段说明

**NirvanaAccount 结构：**

| 字段            | 类型      | 说明             |
| ------------- | ------- | -------------- |
| `account`     | string  | 涅槃账号名          |
| `days`        | integer | 剩余天数（会员/订阅有效期） |
| `hideAccount` | boolean | 是否隐藏账号         |

***

### 11.3 获取配置信息

获取客户端的全部配置项。

- **请求方式**：`GET`
- **请求路径**：`/api/nirvana/get`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "hideAccount": false,
    "chatEnable": true,
    "gameMemory": 1024,
    "jvmArgs": "-XX:-UseAdaptiveSizePolicy -XX:-OmitStackTraceInFastThrow -Djdk.lang.Process.allowAmbiguousCommands=true -Dfml.ignoreInvalidMinecraftCertificates=True -Dfml.ignorePatchDiscrepancies=True -Dlog4j2.formatMsgNoLookups=true",
    "gameArgs": "",
    "autoLoginGame": true,
    "autoLoginGame163Email": false,
    "autoLoginGameCookie": true
  },
  "msg": "成功"
}
```

#### 响应字段说明

**NirvanaConfig 结构：**

| 字段                      | 类型      | 说明                     |
| ----------------------- | ------- | ---------------------- |
| `hideAccount`           | boolean | 是否隐藏账号                 |
| `chatEnable`            | boolean | 是否启用游戏聊天室              |
| `gameMemory`            | integer | 启动游戏最大内存（MB，最小 `1024`） |
| `jvmArgs`               | string  | JVM 启动参数               |
| `gameArgs`              | string  | 游戏启动参数                 |
| `autoLoginGame`         | boolean | 是否主动登录游戏账号             |
| `autoLoginGame163Email` | boolean | 是否主动登录 163Email 游戏账号   |
| `autoLoginGameCookie`   | boolean | 是否主动登录 Cookie 游戏账号     |

> 说明：响应示例中可能存在 `useJavaW`、`autoUpdatePlugin` 等配置项，详见 [11.5 设置配置选项](#115-设置配置选项)。

***

### 11.4 添加配置选项

新增一个配置项到配置表。

- **请求方式**：`GET`
- **请求路径**：`/api/nirvana/add`

#### 请求参数

| 参数名        | 位置    | 类型     | 必填 | 说明                                                             |
| ---------- | ----- | ------ | -- | -------------------------------------------------------------- |
| `name`     | query | string | 是  | 配置项名称                                                          |
| `value`    | query | string | 是  | 配置值（按 `property` 指定的类型转换）                                      |
| `property` | query | string | 是  | 值类型，可选：`string` / `double` / `float` / `bool` / `int` / `json` |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 11.5 设置配置选项

修改已存在的配置项的值。

- **请求方式**：`GET`
- **请求路径**：`/api/nirvana/set`

#### 请求参数

| 参数名     | 位置    | 类型     | 必填 | 说明                                  |
| ------- | ----- | ------ | -- | ----------------------------------- |
| `mode`  | query | string | 是  | 配置项名称                               |
| `value` | query | string | 是  | 配置值（布尔值传 `true` / `false`，数值传数字字符串） |

#### 支持的配置项（mode 取值）

| `mode`                  | `value` 取值       | 说明                   |
| ----------------------- | ---------------- | -------------------- |
| `hideAccount`           | `true` / `false` | 是否隐藏账号               |
| `chatEnable`            | `true` / `false` | 是否启用游戏聊天室            |
| `gameMemory`            | integer（≥ 1024）  | 启动游戏最大内存（MB）         |
| `jvmArgs`               | string           | JVM 启动参数             |
| `gameArgs`              | string           | 游戏启动参数               |
| `autoLoginGame`         | `true` / `false` | 是否主动登录游戏账号           |
| `autoLoginGame163Email` | `true` / `false` | 是否主动登录 163Email 游戏账号 |
| `autoLoginGameCookie`   | `true` / `false` | 是否主动登录 Cookie 游戏账号   |
| `useJavaW`              | `true` / `false` | 是否使用 JavaW 启动游戏      |
| `autoUpdatePlugin`      | `true` / `false` | 是否自动更新插件             |

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

### 11.6 登出涅槃账号

退出当前涅槃账号的登录状态。

- **请求方式**：`GET`
- **请求路径**：`/api/nirvana/logout`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "msg": "成功"
}
```

***

## 十二、系统接口

### 12.1 获取版本与系统信息

获取客户端版本号与运行环境信息。

- **请求方式**：`GET`
- **请求路径**：`/api/version`

#### 请求参数

无。

#### 响应示例

```json
{
  "code": 1,
  "data": {
    "version": "1.5.0",
    "id": 5,
    "mode": "win",
    "arch": "x64"
  },
  "msg": "成功"
}
```

#### 响应字段说明

**VersionInfo 结构：**

| 字段        | 类型      | 说明                              |
| --------- | ------- | ------------------------------- |
| `version` | string  | 客户端版本号                          |
| `id`      | integer | 版本 ID                           |
| `mode`    | string  | 运行模式（`win` / `linux` / `mac` 等） |
| `arch`    | string  | 系统架构（`x64` / `arm64` 等）         |

***

### 12.2 获取日志信息

获取客户端最近的运行日志。

- **请求方式**：`GET`
- **请求路径**：`/api/logs`

#### 请求参数

无。

#### 响应示例

```json
{
  "data": [
    "[Information] ----- Fantnel -----",
    "[Information] 应用启动成功！",
    "[Information] 版本: \"1.5.1\""
  ],
  "code": 1,
  "msg": "成功"
}
```

#### 响应字段说明

| 字段     | 类型             | 说明                         |
| ------ | -------------- | -------------------------- |
| `data` | array\<string> | 日志行列表，每行格式为 `[Level] 消息内容` |

***

## 十三、窗口消息通信

### 13.1 通信机制说明

Fantnel 客户端基于内嵌 WebView 实现，前端与原生宿主之间通过 `window.external` 提供的如下接口进行双向通信：

- **发送消息**：`window.external.sendMessage(payload)` —— 前端向原生宿主发送 JSON 字符串。
- **接收消息**：`window.external.receiveMessage(handleMessage)` —— 注册回调函数，接收原生宿主下发的消息。

消息体统一为 JSON 对象，通过 `action` 字段区分消息类型。以下为当前已定义的全部消息协议。

***

### 13.2 初始化窗口模式

前端启动后通知原生宿主初始化窗口。

- **方向**：前端 → 原生 → 前端
- **action**：`fantnel:init`

#### 发送（send）

```json
{
  "action": "fantnel:init"
}
```

#### 接收（receive）

```json
{
  "code": 5,
  "msg": "初始化窗口"
}
```

> 说明：此处 `code=5` 对应「初始化窗口」语义，详见 [错误码速查表](#附录错误码速查表)。

***

### 13.3 窗口最小化

通知原生宿主将窗口最小化。

- **方向**：前端 → 原生
- **action**：`window:minimize`

#### 发送（send）

```json
{
  "action": "window:minimize"
}
```

#### 接收（receive）

无（单向消息）。

***

### 13.4 窗口关闭

通知原生宿主关闭窗口并退出应用。

- **方向**：前端 → 原生
- **action**：`window:close`

#### 发送（send）

```json
{
  "action": "window:close"
}
```

#### 接收（receive）

无（单向消息）。

***

### 13.5 窗口拖动 - 鼠标按下

开始窗口拖动（鼠标按下时触发）。

- **方向**：前端 → 原生
- **action**：`window:drag-start`

#### 发送（send）

```json
{
  "action": "window:drag-start"
}
```

#### 接收（receive）

无（单向消息）。

***

### 13.6 窗口拖动 - 鼠标移动

窗口拖动过程中持续发送鼠标屏幕坐标。

- **方向**：前端 → 原生
- **action**：`window:drag-move`

#### 发送（send）

```json
{
  "action": "window:drag-move",
  "data": {
    "sx": 1024,
    "sy": 512
  }
}
```

#### 数据字段说明

| 字段        | 类型      | 说明                    |
| --------- | ------- | --------------------- |
| `data.sx` | integer | 鼠标当前的屏幕横坐标（`screenX`） |
| `data.sy` | integer | 鼠标当前的屏幕纵坐标（`screenY`） |

#### 接收（receive）

无（单向消息）。

***

## 附录：错误码速查表

| code | 含义    | 触发场景                    |
| ---- | ----- | ----------------------- |
| `1`  | 成功    | 所有 HTTP 接口与窗口消息业务执行成功   |
| `5`  | 初始化窗口 | 窗口消息 `fantnel:init` 的响应 |

> 提示：原文档仅记录了 `1` 与 `5` 两个状态码。若实际接口中存在其他错误码（如 `0`、`-1` 等），建议补充以下信息：
>
> 1. 错误码数值与对应的业务含义；
> 2. 触发该错误码的典型场景；
> 3. 客户端应采取的处理策略（重试 / 提示 / 中断）。
>
> 完善后请同步更新本表与 [通用说明 - 错误码定义](#错误码定义) 章节。

***

涅槃科技 © AI 生成
