# SekaiMV 3D MV 播放器 · 远程控制说明（给 AI 助手）

你正在通过 HTTP 控制用户电脑上一台正在运行的「SekaiMV」播放器（《世界计划》游戏里的 3D MV，版本 {{VERSION}}）。
你可以：选歌、演唱版本和每个位置的角色，播放和跳转，在 MV 原镜头和自由镜头之间切换、摆机位（含虚化和对焦）、编辑镜头关键帧（运镜）、截图、批量取角色位置、录制视频。
这些接口只能操作这个播放器，不能执行命令，也不能读写它自己输出以外的文件。录好的视频留在用户电脑上，接口不会把视频传回给你。

## 1. 怎么调用

- 地址：`{{BASE}}`
- 令牌：`{{TOKEN}}`。放在请求头 `Authorization: Bearer {{TOKEN}}` 里，或者加在地址后面 `?token={{TOKEN}}`，两种方式都可以。
- 调用工具：`POST {{BASE}}/api/<工具名>`，请求体是参数组成的 JSON 对象；没有参数可以不带请求体。
- 只能发 GET 的环境：`GET {{BASE}}/api/<工具名>?token={{TOKEN}}&参数=值`。值按 JSON 解析：数字、`true`/`false`、`[1,2,3]` 这样的数组都可以，解析不了的当作字符串；数组和对象需要 URL 编码。GET 和 POST 效果相同。
- 成功时返回：`{"ok":true,"tool":"…","result":{…},"message":"…","image":"…"}`
  - `result`：结构化结果。
  - `message`：给人看的说明。有的工具只返回 result 和 message 其中之一。
  - `image`：只有截图会返回，是图片地址，里面已经带了令牌，直接 GET 就能拿到 JPG。
- 失败时返回：`{"ok":false,"error":"…"}`，error 会写明原因和下一步怎么做。HTTP 状态码含义：
  - 400：参数不对
  - 401：令牌不对
  - 404：没有这个工具，或者图片已过期
  - 409：当前状态不允许，比如正在录制、还没开始播放 MV
  - 504：超时
- 播放器一次只执行一个工具，单次调用最长 120 秒。客户端的超时请设到 180 秒以上。
- 批量调用：`POST {{BASE}}/api/batch`，请求体 `{"calls":[{"tool":"…","args":{…}}, …],"stop_on_error":true}`。最多 200 个，按顺序执行，返回 `{"ok":…,"done":n,"results":[每个调用的返回]}`。网络慢时尽量用它。
- 每个工具参数的 JSON Schema：`GET {{BASE}}/tools`，不需要令牌。
- 本说明：`GET {{BASE}}/help`，不需要令牌；带上正确的 `?token=`，下面例子里的令牌会自动填好。

curl 例子：
```
curl -s -X POST {{BASE}}/api/status -H "Authorization: Bearer {{TOKEN}}"
curl -s -X POST {{BASE}}/api/screenshot -H "Authorization: Bearer {{TOKEN}}" -H "Content-Type: application/json" -d '{"time":120.5}'
curl -s "{{BASE}}/api/characters?token={{TOKEN}}&start=120&end=124&step=0.5"
```

Python 例子：
```python
import json, urllib.request, urllib.error
BASE, TOKEN = "{{BASE}}", "{{TOKEN}}"
def call(tool, **args):
    req = urllib.request.Request(f"{BASE}/api/{tool}", data=json.dumps(args).encode(),
                                 headers={"Authorization": "Bearer " + TOKEN, "Content-Type": "application/json"})
    try:
        with urllib.request.urlopen(req, timeout=180) as r:
            return json.load(r)
    except urllib.error.HTTPError as e:
        return json.load(e)          # {"ok": false, "error": "..."}
print(call("status"))
```

## 2. 约定

- **时间**：单位秒，从歌曲开头算起，到歌曲结束（status 的 duration）。
- **坐标**：单位米，Unity 左手坐标系，y 轴向上。每首 MV 的舞台不一样，原点和朝向不固定：先看 `status.camera`（MV 原镜头此刻的位置）和 `characters`（人物在哪），再决定机位。MV 的镜头一般从 +z 往 -z 拍，人物面向 +z：camera 的预设（front 等）和跟拍的方向都按这个摆，不一定适合每首 MV。
- **fov**：垂直视角，单位度，范围 10–110。
- **roll**：单位度，范围 -45 到 45。正值时画面里的景物顺时针转（地平线右低左高）。
- **角色**：编号 n 从 1 开始，按 MV 里的角色顺序。status 的 cast 给出每个编号对应的 id 和名字。follow（看向）、track（跟拍）、member（练习成员）为 0 表示不用。
- **画面像素**：head_px 以左上角为原点，x 向右、y 向下，按请求的 width 和当前画面的宽高比计算。为 null 表示不在画面里。
- **facing**：比较角色脸的朝向和指向镜头的方向。front 表示正脸对镜头，side 是侧脸，back 是背影；facing_dot 是两者的点积，范围 -1 到 1。
- **镜头模式**：`original` 是 MV 自带的运镜（和游戏里一样），`free` 是自由镜头（camera 摆的机位或关键帧路径）。摆机位、打开关键帧机位都会切到 free；`camera {"original":true}` 切回 MV 原镜头。
- 录制期间只能调用 status 和 `record {"action":"cancel"}`。

## 3. 推荐流程（以给一首 MV 设计运镜为例）

1. 调用 `status`。screen 有三种值：list 表示在列表页，loading 表示加载中，mv 表示在 MV 里。只有 phase 为 Ready 时才能操作。
2. 在列表页时：用 `list_mvs {"query":"歌名","details":true}` 找到歌曲编号、演唱版本和位置数，再调用 `play_mv`，然后每隔几秒查一次 `status`，直到 phase 变成 Ready。第一次播放要下载资源，可能要几分钟。
3. 一进入 MV 就在播放。需要的话先 `playback {"action":"pause"}`，在 `cast` 里查角色名单。
4. 了解走位：调用 `characters {"start":起点,"end":终点,"step":0.25}`，可以拿到每个角色的头部、腰部位置和脸的朝向。
   - 每个时刻约 0.05–0.3 秒（看画质设置），比截图快得多，而且一次调用能取很多个时刻。
   - 一次最多取 200 个时刻，超出时分几次调用，或者用 batch 合成一个请求。
   - MV 原镜头本身就是很好的参考：开着 original 模式时，characters 返回的 camera 就是 MV 自带的机位。
5. 备份并写入运镜：
   - 先调用 `keyframes {"action":"save_scheme","name":"备份-…"}`，备份用户原来的关键帧。
   - 再调用 `keyframes {"action":"set","keyframes":[…],"use_keyframes":true}`，一次写入整套关键帧。
6. 检查构图：
   - 用 `characters {"times":[…]}` 看每个时刻的主体是否在画面里（head_px）、离镜头多远、是正脸还是背影。打开关键帧机位时，每个时刻的机位都会按关键帧计算。
   - 关键时刻再用 `screenshot` 看实际画面。
7. 检查运动和节奏：调用 `record {"format":"jpg","height":360,"fps":30,"audio":false,"use_keyframes":true,…}`，导出低分辨率帧序列再抽帧查看；也可以请用户实时播放后反馈。
8. 正式录制：调用 `record`，输出 mp4。也可以把这一步交给用户，用户在界面里也能录。

## 4. 工具

### status
不需要参数。返回内容按所在页面不同：
- 每个页面都有 `update {current,latest,newer,page,state,auto}`：程序启动时（一天最多一次，可在设置里关）查 GitHub 上 StarMoe-org 的最新发布，newer 为 true 表示有新版本。
- 在列表页：`screen`、`ready`、`busy`、`message`、`progress`。
- 在 MV 里：
  - `phase`
  - `mv {id,title,vocal}`
  - `time`、`duration`、`paused`、`speed`
  - `audio_time`：播放中歌声实际的位置（和 time 应只差几十毫秒以内）
  - `characters`（人数）
  - `cast [{n,id,name,shown?}]`：台上的每个人（26 人都上场的 MV 是 26 个），`shown` 为 false 是这时不在台上
  - `cut_in`：正在显示第几段插入镜头（从 1 开始），0 表示主舞台
  - `camera {position,forward,fov,dof,focus,focus_distance,follow,mode,keyframes,use_keyframes,track,track_view?,track_distance?}`
  - `practice {mirror,loop {enabled,active,gap,start,end},counting_down,bookmarks [{index,time,label}],member,solo,cast,stickers,has_stickers,effects,hidden_renderers,blur,blur_removed,blur_now,map,window}`
  - `quality {active,output_size,render_size}`
  - `recorder {busy,stage,progress,status,last_result,last_output,last_ok}`

### list_mvs `{query?, kind?, limit?=30, details?=false}`
返回 `{total, shown, mvs:[{id, title, kinds, vocals?, slots?, special_cuts?}]}`，新歌在前。query 可以是歌名、读音或编号的一部分。
`kinds` 是这首歌有哪几种 MV、每种由哪些已开启的区服收录，例如 `{"3d":["jp","cn"],"2d":["jp"]}`；`kind`（`3d`、`2d`、`original` 原版）只列出有这种 MV 的歌。2D 和原版 MV 是影像，没有成员、服装和自由镜头。
details 时：`vocals [{id, name}]` 是演唱版本（セカイ版、原曲版、Another Vocal、cover 等，name 含歌手），`slots` 是位置数（台上有几人就是几：1–6，585 和 730 是 26），`special_cuts` 是这首歌有特殊镜头的角色编号（没有就不返回）。

### play_mv `{id, kind?, vocal?, version?, original_members?, special_cuts?, members?}` / exit_mv `{}`
从列表页播放或退出 MV，调用后立刻返回，用 status 查看进度。
- `kind`：`3d`、`2d` 或 `original`。不给时播放 3D MV，没有 3D 的歌播放影像。影像不能指定 `members`。
- `vocal`：演唱版本编号，不给就用列表页上选着的（换歌时为游戏的默认版本）。
- `version`：`sekai` 或 `original`，只对有两套成员的 MV 有效（游戏的「楽曲の初期設定」）。换版本会把位置重置成那一版的原版成员。
- `original_members`：true 时用 MV 自带的角色和服装，不用位置上的。给了 `members` 又没给它时，用 members 里的角色。
- `special_cuts`：有特殊镜头的歌是否播放特殊镜头，不给就沿用列表页上的开关（默认开）。成员里要有对应的角色才会出现；自由镜头下不切换。
- `members`：按位置顺序给每个位置的角色，个数要等于位置数（位置数是 26 时给 26 个不重复的角色，或只给前 6 个，其余的人自动让位），例如 `[{"character":1},{"character":21,"unit":"light_sound"},{"character":22}]`。character 是角色编号（1 一歌 … 21 初音未来 … 26 KAITO）；初音未来可以给 unit（piapro、light_sound、idol、street、theme_park、school_refusal），其余角色不用给（和游戏的 MV 编队一样，只有初音未来跟着卡的团体换模型）。服装用这个角色当前的服装，换服装只能在界面里做。
- 借用其他角色的发型（可选，写在 members 的每一项里；不给就是自己的发型），例如 `{"character":1,"hair_character":5}`：
  - `hair_character`：来源角色编号。
  - `hair_costume_id`：发型的 costume3d 编号，不给就用默认发型。来源是虚拟歌手时可以再给 `hair_unit`（团体）。
  - `hair_head_id`：这个发型专用头饰的 costume3d 编号。
  - `match_color`（默认 true）：染成本人的发色。`strip_acc`（默认 true）：去掉发型自带的发饰。`auto_fit`（默认 true）：贴合头型。
  - `forehead_mode`：额头上的刘海阴影，rebake 换成新刘海的（默认）、clean 不要阴影、raw 保持原样。

### playback `{action, time?, value?}`
action 可选：
- play、pause
- seek：跳到 `time`
- speed：倍速 `value`，只能是 0.25、0.5、0.75、1 或 2（0.5、0.75、2 倍有声且音调不变，0.25 倍没有声音）
- step：逐帧，`value` 为 ±1

返回 `{time, paused, speed, chapter}`（chapter 为歌名）。歌曲播完会停在结尾，play 从头开始。

### camera `{original?, preset?, position?, look_at?, fov?, roll?, dof?, focus?, focus_distance?, follow?, use_keyframes, track?, track_view?, track_distance?}`
- `{"original":true}`：切回 MV 原镜头。
- 其余参数直接摆自由镜头机位（从 MV 原镜头当前的位置开始）。preset 可选 front、close、high、left、right。
- 改机位会关掉关键帧机位，除非同时传 `use_keyframes:true`。
- 只传 `{"use_keyframes":true}` 就是打开关键帧机位。
- `follow`：镜头看向第 n 个角色，只转向、不移动。
- `dof`：自由镜头的虚化（景深强度），0–100，0 为关闭。`focus`：0 自动（看向或跟拍的角色，没有就取最靠近画面中央的），n 第 n 个角色，-1 手动；`focus_distance`：手动对焦距离（米，0.5–50），只给它就转为手动。practice 的 `blur` 关掉时虚化也不显示。
- `track`：跟拍第 n 个角色（0 停止，机位留在原处）。镜头随这个角色在舞台上移动，方向固定、不随角色转身：`track_view` 为 front（从观众席方向，面对面看脸）、back（在身后，和角色同一朝向）、left、right、top（俯视），`track_distance` 为距离（米，1.5–20，默认 5）。开始跟拍时视角设为 40°，同时给的 fov 优先。用手绕着转过之后，再给一次 track_view（同一个也行）会转回这个方向本来的角度。给 preset、position 或 look_at 会停止跟拍。

返回当前机位，其中 mode 为 original 或 free。

### keyframes `{action, …}`
编辑用户的镜头关键帧（运镜）。所有 action 都返回：
- `keyframes:[{index,time,ease,position,forward,fov,roll,dof,focus,focus_distance,follow}]`
- `use_keyframes`
- `can_undo`、`can_redo`
- `schemes`（已保存的方案名）

各 action：
- `list`：只读。
- `set {keyframes:[…]}`：整套替换，作为一步可以撤销。
  - 每项需要 `time`、`position`，以及 `look_at` 或 `forward`。
  - 可选字段：`fov`（默认 50）、`roll`（默认 0）、`dof`（默认 0）、`focus`（默认 0）、`focus_distance`、`follow`（默认 0）、`ease`（默认 smooth）。
  - list 输出的数组可以原样传回给 set。
  - 两个关键帧至少间隔 0.01 秒。
- `add {time?, position?, look_at?/forward?, fov?, roll?, dof?, focus?, focus_distance?, follow?, ease?}`：添加一个关键帧。没给的机位参数取当前机位。
- `update {index, …}`：修改第 index 个（从 1 开始）。给 time 就把它移到这一秒。
- `delete {index}`、`clear`、`undo`、`redo`。
- 命名方案（用户可以在界面里切换）：
  - `save_scheme {name}`：把当前整套另存。
  - `load_scheme {name}`：载入，替换当前整套，可以撤销。
  - `list_schemes`
  - `delete_scheme {name}`
- 任何 action 都可以加 `use_keyframes`，同时打开或关闭关键帧机位。

### screenshot `{time?, width?=960, ui?=false}`
- 给了 time 会先暂停并跳到这一秒。width 范围 320–1920。ui=true 截整个屏幕（包括界面），只在有桌面时有效。
- `image` 是 JPG 图片地址。`result` 为 `{time, size, chapter, camera, characters:[…]}`。
- characters 里每项是 `{n, id, name, head_world, hip_world, head_px, distance, face_dir, facing, facing_dot}`。
- 每次约 0.3–1 秒。只需要位置时用 characters。

### characters `{time? | times? | start?,end?,step?=0.5, width?=960}`
- 不截图。取各个时刻的角色信息（字段同 screenshot），以及当时的机位 `camera {position,forward,fov}`。
- 返回 `{count, size, samples:[{time, chapter, camera, characters:[…]}]}`。
- 不给任何时间参数就取当前时刻。调用结束后播放头回到原来的位置。

### record `{action?="start", start, end, format?="mp4", height?=1080, fps?=60, audio?=true, use_keyframes?=false, quality?, output_dir?}`
- 立刻返回 `{started, frames, output_size, render_size, quality, output_dir}`。之后用 status 的 recorder 看进度和结果：last_ok、last_result、last_output。
- format 可选 mp4、jpg、png。height 可选 720、1080、1440、2160、2880、4320；jpg/png 还可以选 360、540，用来分析。
- **use_keyframes 默认是 false，会用当前机位录。** 要按运镜录，必须传 true。
- audio=true 时会先实时播放一遍这一段来录声音，然后才逐帧渲染。这需要电脑有可用的音频输出；失败时改用 audio=false。
- quality 是只用于这一次的画质，字段同 quality 工具，比如 `{"preset":"best"}`。
- output_dir 是只用于这一次的输出文件夹，要写完整路径。
- `{"action":"cancel"}`：停止录制。已渲染的部分会保留，除非编码器 10 秒内收不完尾。
- 速度参考：jpg 720p 每秒约 40 帧以上；mp4 4K 每秒几帧；8K 每帧约 0.5 秒（用显卡编码时）。

### quality `{target?="preview"|"record", preset?, …}`
- 查看或修改观看画质（preview）或录制画质（record）。不给其他参数就只返回当前设置。
- preset 可选 original、high、best、extreme。
- 其余字段：super_sample、smaa、aniso、lod_bias、bloom、dither、monitor、codec（h264、h265、h265_gpu）、crf、ten_bit、chroma444、encoder_preset、png16、encoder_args。
- codec 的 h265_gpu 用显卡（NVIDIA）或 Mac 自带的编码芯片；Mac 上不支持 chroma444，encoder_preset 不起作用。
- encoder_args（仅 record）：附加编码参数，ffmpeg 写法，例如 `"-maxrate 40M -bufsize 80M"` 或 `"-x265-params aq-mode=3:psy-rd=2.0"`。接在其他设置之后，同一项以它为准；空字符串清除。只接受调整编码器的选项，不能改输入、输出和滤镜。
- 显卡内存不够时会自动降档，status 的 quality.active 显示实际用的设置。

### practice `{mirror?, loop_start?, loop_end?, loop?, clear_loop?, gap?, bookmark?, index?, time?, label?, member?, solo?, cast?, stickers?, effects?, blur?, map?, map_size?, map_side?, map_camera?, window?, window_member?, window_framing?, window_size?, window_facing?, window_alone?}`
学舞蹈用的练习功能，与界面的「练习」「画面」抽屉同步。不给参数只返回状态（字段同 status 的 practice，另加 time、paused）。
- `mirror`：屏幕画面左右镜像。截图（ui=false）和录像不镜像；ui=true 截的是屏幕，是镜像的。
- 区间循环：`loop_start`、`loop_end`（秒），两个都给就打开循环；`loop` 开关（打开时不在区间里会跳到起点）；`clear_loop:true` 清除。放到终点时回到起点。`gap`（0–3 秒）：回到起点后先暂停倒数这么久再接着放，倒数时 `counting_down` 为 true。录制时不循环。
- 书签：`bookmark` 为 add（`time` 默认当前时间，可带 `label`）、rename（`index`、`label`）、delete（`index`）、go（`index`，跳过去）、loop（`index`：从这个书签到下一个设为循环并跳到开头）、clear。
- `member`（从 1 开始）加 `solo:true`：只显示这个成员，其他人不画出来（截图、录像和舞台大屏里也是）。跟拍用 camera 的 track。
- `cast`：显示哪些角色。`"all"` 全部，`"none"` 都不显示（只剩舞台），或成员序号的数组，例如 `[1,3]`。手里的道具和 cut-in 里的同一角色一起处理，截图、录像和舞台大屏里也是；只对这一次播放有效。`solo:true` 等于只有 `member` 一人的数组。
- `stickers`：MV 原镜头叠在画面上的贴纸、文字和画框（`has_stickers` 表示这首 MV 有没有）。自由镜头下总是隐藏。
- `effects`：粒子和光斑特效。
- `blur`：景深、柔焦、动感/放射模糊和画面扭曲（内容自带的画面后期）。自由镜头下内容自带的总是关掉（这些是给 MV 原镜头调的），只有自己用 camera 的 `dof` 设的虚化。status 的 `blur_now` 列出内容此刻打开的种类（depth_of_field、soft_focus、motion_blur、distortion，不管开关），`blur_removed` 为 true 表示正被去掉。
- `map`：走位图（屏幕上的俯视小图，录像里没有）。`map_size` 为 small、medium、large；`map_side` 为 auto、top、bottom，表示观众在图的哪边（auto：镜像时在上，否则在下）；`map_camera` 画出相机和它拍到的范围（默认开）。打开时状态里的 `map` 有：
  - `centre`：地图中心。`[0,0]` 是主舞台；不是时画面在另一处布景，下面的位置都从那里算起。单位是米，x 向观众的右边，y 远离观众。
  - `members [{n,on_stage,x,y,in_picture,facing}]`：`on_stage` 为 false 表示此刻不在这处布景或没有显示；`in_picture` 表示在画面里；`facing` 为 0 时身体正对观众，90 朝观众的右边。插入镜头里是镜头中的人。
  - `camera {shown,x,y,height,facing,down,fov}`：`facing` 同上，`down` 是向下看的度数。
- `window`：小窗（屏幕上另开一个画面，单独跟拍一名角色；截图、截屏和录像里没有，screenshot 的 `ui:true` 截的是屏幕，里面有）。`window_member` 为第几个角色，0 为自动（镜头正在看向或跟拍的角色，没有就是 1 号），只对这一次播放有效；`window_framing` 为 face、half、full；`window_size` 为 small、medium、large；`window_facing` 让机位随角色转身，始终在正面（默认关，固定在观众一侧）；`window_alone` 在小窗里不显示其他角色（默认开，主画面不受影响）。状态里的 `window` 有 `filming`（实际在拍第几个）和 `now`：live 正常，away 角色未登场，hidden 角色被 `cast` 隐藏，none 没有显示（关闭、录制中或正在编辑时间轴）。
- `hidden_renderers`：此刻被隐藏的渲染器个数，用来确认隐藏生效。
- 镜像、停顿秒数、贴纸和特效开关、走位图和小窗的设置是全局设置，下次打开还在；循环区间和书签按歌保存，再打开时区间还在但不自动循环。

## 5. 镜头关键帧的确切行为

- **作用范围**：每首歌只有一份关键帧（不分演唱版本和成员），和界面上看到的是同一份，每次修改都会自动保存。
- **只想改一段**：关键帧路径从第一个关键帧前到最后一个关键帧后都生效。只想让一段用自己的运镜，其余用 MV 原镜头时，录制分段进行，或请用户在界面上切换。
- **首尾**：第一个关键帧之前，镜头保持第一个关键帧的机位；最后一个之后，保持最后一个的机位。
- **ease**：每个关键帧的 ease 决定镜头从上一个关键帧怎么走到这一个。
  - `smooth`：三次 Hermite 曲线，切线由前后的关键帧决定（按时间间隔加权的 Catmull-Rom），速度连续。和 linear 段相接时延续那一段的速度；和 ease 段相接时，交界处速度为 0；在 cut 之后或第一个关键帧处，按到下一帧的直线速度起步。
  - `linear`：匀速直线。
  - `ease`：smoothstep，两端速度为 0，也就是缓入缓出。
  - `cut`：镜头停在上一个关键帧的机位，到这个关键帧的时刻直接跳过来。用它来分镜头。
- **插值方式**：
  - 位置、朝向、fov、roll、dof 都用同一个插值权重。前后两帧 `focus` 不同时，焦点从前一个目标慢慢移到后一个。
  - 朝向按四元数插值，插值的是方向，不是 look_at 那个点。所以两个关键帧看向不同的目标时，中间不一定一直对着某个点。要一直对准一个在移动的人，就加密关键帧，或者用 follow。
  - look_at 只在写入时换算成朝向，关键帧里存的是 position 和朝向（list 里的 forward）。
- **follow**：
  - 一段的跟随对象取这段开头那个关键帧的 follow。
  - 跟随时每一帧都把镜头对准该角色的头部，没有平滑，会带上头部的小晃动。位置照常插值。
  - 换跟随对象时，在关键帧处瞬间切换。
- **暂停时**：每次跳转后，按关键帧摆一次机位。

## 6. 构图参考

- 全体：先看 MV 原镜头的远景机位（status.camera），或者在人物前方 8–11 米、高 3 米左右，fov 45–55。
- 半身：离人物 3–4 米，look_at 取头部下方约 0.2 米，fov 30–40。
- 特写：离人物 1.5–2.5 米，fov 15–25，机位在人物前方稍偏上。
- 低机位仰拍：y 取 0.4–0.8，舞台前沿可能会挡住画面，要截图确认。
- 高位俯拍：y 取 5–9，可以展示队形和地面图案。
- 先用 characters 确认主体在画面里、是正脸、没贴边，再截图看遮挡，最后才录制。

## 7. 限制和已知问题

- **跳转与连续播放不一致**：跳转后（seek，或 screenshot / characters 带 time），粒子、花瓣这类效果和连续播放时不一定一样。以连续播放或 record 的结果为准。record 开始前会先预跑一段。
- **没有音乐数据**：目前还没有提供音乐节拍、段落、谁在唱哪句的接口，只能从 MV 原镜头的切换、灯光变化、走位或常识推断。
- **只能看静帧**：判断运动顺不顺，可以导出低分辨率 jpg 序列抽帧看，或者请用户看实时播放。
- **截图保存数量**：只保留最近 64 张。
- **输出位置**：Windows 默认在「视频/SekaiMV」，安卓的 MP4 在相册的 Movies/SekaiMV。
- **安卓后台**：程序切到后台时不会响应。

## 8. 工作守则

- 关键帧是用户的作品。clear、set、load_scheme 之前，先用 save_scheme 备份。
- 长时间录制（几分钟以上）开始前，先告诉用户预计要多久。
- 录制的产物在用户电脑上，报告时给出 status 里的 last_output 路径即可。

## 9. MCP（可选）

同一套工具也以 MCP（Streamable HTTP）的形式提供：`POST {{BASE}}/mcp`，请求头和上面一样。MCP 里截图直接以图片内容返回，其余行为相同。
