# RoboParty 充电座固件

萝博派对 USB Type-C PD 电池充电座，最大功率 140W。
RoboParty USB Type-C PD charge-to-battery board, up to 140W.

MCU: STM32F103C8T6 @ 72 MHz，裸机（No OS），双镜像结构（Bootloader + APP），
通过 CH343 USB 转串口与上位机通信，支持串口在线升级。

---

## 1. 目录结构

```
roboparty_charger/
├── 0_Bootloader/          Bootloader 与上位机
│   ├── MCU/               标准外设库（SPL）工程，Keil MDK
│   │   ├── USER/          入口 main.c、工程文件 Template.uvproj
│   │   ├── Com_BIN_Service/  二进制帧协议（帧收发、CRC、升级命令）
│   │   ├── Com_Service/      文本命令行服务（help / reset / power on ...）
│   │   ├── IAP/           串口升级底层（Flash 写入）
│   │   ├── Iap_Upgrade/   App 状态、Boot 参数、RAM 标志（Reset_RAM）
│   │   ├── Pag_Manage/    页面状态机（开机 / 倒计时 / 升级页）
│   │   ├── HARDWARE/      USART / TIM / OLED / Key / Flash 等驱动
│   │   └── OBJ/           编译输出（0_BootLoader.bin / .hex）
│   ├── 上位机/            C# WinForms 上位机（移动机器人上位机.sln）
│   └── 素材/              字模取模工具与 logo
├── 1_APP/                 应用程序（STM32Cube HAL）工程
│   ├── Core/Src|Inc/      应用源码与头文件
│   ├── Drivers/           HAL + CMSIS
│   ├── Iap_Upgrade/       Reset_RAM / Iap_Upgrade（与 Bootloader 必须同源）
│   ├── MDK-ARM/           Keil 工程 ChargeBAT.uvprojx
│   ├── cmake/             CMake 构建脚本
│   └── ChargeBAT.ioc      CubeMX 配置
├── 文档/                  示意图（升级连接、外观）
└── README.md
```

---

## 2. 硬件资源

### 核心

| 项目 | 参数 |
|---|---|
| MCU | STM32F103C8T6，Cortex-M3，72 MHz |
| Flash | 64 KB（0x08000000 ~ 0x0800FFFF） |
| RAM | 20 KB（0x20000000 ~ 0x20004FFF） |

### 串口

| 端口 | 波特率 | 引脚 | 用途 |
|---|---|---|---|
| USART3 | 115200 8N1 | PB10 / PB11 | printf 调试 + 上位机，经 CH343 USB 转串口 |
| USART1 | 115200 8N1 | PA9 / PA10 | RS485（MAX13487 自动方向），BMS Modbus RTU 主机 |

### 模拟采样（ADC1 + DMA，三通道）

| 通道 | 引脚 | 用途 | 换算 |
|---|---|---|---|
| ADC_IN0 | PA0 | 充电电流 | `I = adc/4095*3.3/0.4536` |
| ADC_IN1 | PA1 | 电池电压 | `V = adc/4095*3.3/0.0449` |
| ADC_IN2 | PA2 | 充电电压 | `V = adc/4095*3.3/0.0909` |

> 换算系数与分压电阻对应关系（4.7k/47k、4.7k/100k）需结合原理图复核，见第 8 节。

### 定时器

| 定时器 | 配置 | 用途 |
|---|---|---|
| TIM1_CH1 | PSC 7199 / ARR 99，100 Hz | 风扇 PWM（PA8） |
| TIM2_CH4 | PSC 0 / ARR 7199，10 kHz | 充电电流给定 PWM（PA3） |
| TIM3_CH1/2/3 | PSC 0 / ARR 500 | R/G/B 灯 PWM（PA6 / PA7 / PB0） |
| TIM4_CH1 | PSC 7199 / ARR 99，10 ms | 按键扫描时基 |

### GPIO 功能

| 功能 | 引脚 | 说明 |
|---|---|---|
| 按键 | PA5 | 低电平有效，需外部上拉，10 ms 扫描 |
| 指示灯 R / G / B | PA7 / PB0 / PA6 | TIM3 三通道 PWM |
| 蜂鸣器 | PA4 | 有源蜂鸣器 |
| 风扇 | PA8 | TIM1_CH1 PWM |
| 升压使能 | PB3 | 高电平使能（CHG_EN） |
| 电池在位检测 | PB4 | BAT_INST |
| 红外接收 / 发射 | PB6 / PB7 | 在位/对位检测 |
| I2C SCL / SDA | PB8 / PB9 | TMP100 温度 + CH224 PD 协议芯片（地址 0x23） |
| 外挂 Flash | PB12 / PB13 / PB14 / PB15 | W25Q128，CS / CLK / MISO / MOSI |
| OLED12864 | PB1 / PB2 | 软件 I2C，SCL / SDA |

> 电流给定 PWM 输出在 **PA3（TIM2_CH4）**，早期文档误将其列在"电流检测"下，实际此处为输出。

---

## 3. Flash 分区与启动流程

| 区域 | 地址范围 | 大小 | 说明 |
|---|---|---|---|
| Bootloader | 0x08000000 ~ 0x08003BFF | 15 KB | 上电先运行 |
| Boot 参数 | 0x08003C00 | 1 KB | `Boot_Cfg`（Bootloader 尾部） |
| APP1（应用） | 0x08004000 ~ 0x0800F7FF | **45 KB 可用** | 实际可写代码上限 |
| App1 状态 | 0x0800F800 | 1 KB | `App1_sta`：Size / OK / crc |
| APP 配置 | 0x0800FC00 | 1 KB | `ConfigData`，magic 0xAA55，36 字节 |

> 注意：`Iap_Upgrade.h` 里 `APP1_Size` 宏写的是 48 KB，但尾部 3 KB 已被 `App1_sta`（0x0800F800）
> 和配置页（0x0800FC00）占用，**APP 代码实际只有 45 KB 空间**。
> Keil 工程的 IROM 上限是 64 KB（0x10000），超过 45 KB **不会**报错，需人工盯 `Program Size`。
> 当前 APP 约 37.3 KB（38248 B），余量约 7.6 KB。

启动流程：

```
上电/复位
  └─ Bootloader main()
       ├─ 读 RAM 标志 0x20004C00（Reset_RAM）
       │    ├─ 有效 → 按 next_boot 分发
       │    │     0x00 default → 开机 Logo + 倒计时 → 校验 APP → 跳 APP
       │    │     0x01 fast    → 直接跳 APP
       │    │     0x02/0x04    → 进入升级页（Pag_download_PC）
       │    │   取出后立即清标志，避免下次复位误入升级页
       │    └─ 无效 → 开机 Logo + 3 秒倒计时 → 校验 APP CRC → 跳 APP
       └─ 跳转前校验：App1_sta.OK == 1 且 App1_sta.crc == 实际 CRC16
```

`Reset_RAM` 固定放在 `0x20004C00`（RAM 第 19 KB 处），两块镜像的 `.bss` 与栈都不覆盖该地址，
因此软复位后标志仍然有效。**该结构体在 Bootloader 与 APP 中必须保持完全一致。**

---

## 4. 通信协议

### 4.1 链路

上位机 → CH343 → USART3（115200 8N1）。同一个串口上有两套协议，按当前运行的镜像区分：

| 镜像 | 协议 | 触发方式 |
|---|---|---|
| Bootloader | 二进制帧（0xAE 0xB0） | 固定帧头 |
| Bootloader | 文本命令行 | `命令 + \r`，带 ECHO |
| APP | 文本指令 | `名称:值;` |

### 4.2 二进制帧（仅 Bootloader）

```
AE B0 | LEN_H LEN_L | Role_TX | Role_RX | CMD_H CMD_L | DATA[n] | CRC_H CRC_L
```

- `LEN` = 数据长度 + 10，大端
- `CRC16-Modbus`（初值 0xFFFF、多项式 0xA001）覆盖「帧头 → 数据末尾」，**大端**
- 角色：`0x01` 机器人主机（MCU）、`0x09` PC、`0x0F` 广播；接收方非本机且非广播时原样转发

主要命令字：

| CMD | 用途 | 载荷 |
|---|---|---|
| `0x00AC` / `0x00AB` | ACK / NAK | ACK：CMD(2)+帧号(2)；NAK：CMD(2)+错误码(1)+帧号(2)+CRC(2) |
| `0x00B0/0xB1/0xB2` | 升级 开始/数据/结束 | Begin：`文件名;大小;CRC;`；Data：包号(2)+1024 字节 |
| `0x00F7` | 文本透传 | ASCII 文本，`\r` 结尾 |
| `0x0000` / `0x8000` | 询问/应答设备信息 | 处理已注释，**当前无应答** |
| `0x00A0~C2` / `0x00BE` | 蓝牙 OTA / 语音升级 / BT 状态 | 仅定义，未实现 |

错误码：`0x00` 成功、`0x01` 未开始、`0x02` CRC 错、`0x03` 数据错、`0x04` Flash 错、`0x05` 未授权、`0xF0` 帧长不足、`0xFF` 不回复。

### 4.3 APP 文本指令

格式 `名称:值;`，可一条报文连发多条，**大小写敏感**，无校验、无 ACK。

| 指令 | 值域 | 应答 | 说明 |
|---|---|---|---|
| `ICTRL:n` | 0–100 | 无 | 充电电流给定（TIM2_CH4） |
| `CHG_EN:n` | 0/1 | 无 | 充电使能（PB3） |
| `R:n` `G:n` `B:n` | 0–100 | 无 | RGB 灯 PWM |
| `FAN:n` | 0–100 | 无 | 风扇转速 |
| `SAVE:1` | 1 | 无 | 写 Flash 配置页 |
| `SW_DATE:xxxxxxxxxxxx` | 12 字符 | 无 | 软件日期 |
| `CHRG_SN:xxxxxxxxxxxxxxxx` | 16 字符 | 无 | 序列号 |
| `CHRG_INFO:` | — | 多字段串 | 全量状态查询 |
| `BAT_INST:` / `IR_REC:` | — | `BAT_INST:n` / `IR_REC:n` | 单项查询（应答**无分号**） |
| `BAT_SOC:` / `BAT_SOH:` | — | `BMS_SOC:x%;` / `BMS_SOH:x%;` | 取 BMS 缓存值 |
| `BOOT:1` | 1 | `BOOT:OK;` 后复位 | 跳转 Bootloader（见 4.4） |

`CHRG_INFO` 应答字段顺序：

```
CHRG_SN:...; SW_DATE:...; R:n;G:n;B:n;FAN:n; BAT_INST:n; IR_REC:n;
CHRG_V:x.xV; CHRG_I:x.xA; BAT_V:x.xV; ICTRL:n; CHG_EN:n;
[BAT_INST 为 1 时追加] BMS_SOC:x%; BMS_SOH:x%;
```

Bootloader 的文本命令行（`命令 + \r`）：`help`、`reset`、`power on`、`if config`、`test`。

### 4.4 升级流程

```
① APP 运行中：上位机发 "BOOT:1;"
     → MCU 关充电/电流给定/风扇 → 回 "BOOT:OK;"
     → 置 RAM 标志 next_boot=0x02 → NVIC_SystemReset()
② Bootloader 启动：读到标志 → 清标志 → 进入 Pag_download_PC
     串口输出 "\fRoboParty"（0x0C 打头，可作识别标记），OLED 显示 "Firmware Upgrade"
③ 上位机发 CMD_Upgrade_Begin："MCU.bin;<size>;<crc>;"  → 回 ACK
     └ 文件名含 MCU.bin 才写 APP 区；含 Pico.c 则直接跳回 APP
④ 逐包发 CMD_Upgrade_data：包号(2) + 最多 1024 字节，偏移 = 包号 × 1024
     └ 包号 < 期望：ACK 后丢弃（重传容忍）；包号 > 期望：NAK 带期望包号
⑤ CMD_Upgrade_End（空载荷）→ MCU 整片 CRC 比对
     ├ 成功：写 App1_sta → 开机倒计时 → 跳 APP
     └ 失败：清 App1_sta.OK → 停在升级页，需重新升级
```

示例帧（CRC 已计算，可直接发送）：

```text
升级开始（MCU.bin;38576;12345;）
AE B0 00 1E 09 01 00 B0 4D 43 55 2E 62 69 6E 3B 33 38 35 37 36 3B 31 32 33 34 35 3B 40 55

升级结束
AE B0 00 0A 09 01 00 B2 1C 30

ACK（确认 0x00B0）
AE B0 00 0E 01 09 00 AC 00 B0 00 00 85 DD
```

> 未使用 `BOOT:1;` 时，也可在开机 3 秒倒计时内直接发 `CMD_Upgrade_Begin` 切入升级页。

---

## 5. 编译与烧录

### 编译

| 镜像 | 方式 | 产物 |
|---|---|---|
| Bootloader | Keil 打开 `0_Bootloader/MCU/USER/Template.uvproj`，AC5 | `MCU/OBJ/0_BootLoader.bin` |
| APP | Keil 打开 `1_APP/MDK-ARM/ChargeBAT.uvprojx`，AC6 | `MDK-ARM/ChargeBAT/ChargeBAT.bin` |
| APP（可选） | `1_APP` 下 CMake + `CMakePresets.json` | `build/` |

命令行编译示例：

```bat
"D:\Program Files\keil_v5\UV4\UV4.exe" -b "1_APP\MDK-ARM\ChargeBAT.uvprojx" -j0 -o build.log
```

### 烧录

1. **Bootloader 必须先烧**：SWD/JLink 烧 `0_BootLoader.bin` 到 `0x08000000`。
2. **APP 烧到 `0x08004000`**，不要覆盖 Bootloader。
3. APP 首次烧录后，`App1_sta` 里没有有效记录，Bootloader 会判定固件无效而停在升级页；
   正常做法是通过上位机走一次串口升级，让 Bootloader 自己写入 `App1_sta`。
4. 若用 SWD 直接烧 APP，可在烧完后手工补写 `App1_sta`（Size / OK=1 / CRC），
   或用上位机发一次完整升级流程。

---

## 6. 上位机

`0_Bootloader/上位机/移动机器人上位机.sln`（C# WinForms，.NET Framework）。

| 文件 | 作用 |
|---|---|
| `Class_COM_B.cs` | 二进制帧组帧/解析、README 4.2 协议实现 |
| `Class_CRC16_Modbus.cs` | CRC16-Modbus |
| `Form_main.cs` | 主界面、串口收发、升级入口、文本发送 |
| `Form_Upgrade_Bootloader.cs` | 固件升级流程（1024 字节分包） |
| `Form_COM_B_helper.cs` | 协议调试助手 |
| `Form_debug_chart.cs` / `Form_debug_text.cs` | 曲线与调试文本 |

---

## 7. 按键与显示

单个物理按键 PA5，TIM4 10 ms 扫描，消抖 20 ms：

| 动作 | 功能 |
|---|---|
| 单击 | 切换 OLED 页面（总览 / 电量功率） |
| 双击 | OLED 纵向翻转 + 横向镜像 |
| 长按 ≥ 1 s | 清除异常锁存，回总览页（当前唯一的人工复位入口） |

OLED 页面由 `gImage_SUM_INFO`（总览）与 `gImage_PD_PWR`（电量功率）构成。

---

## 8. 已知问题与待办

**功能**

1. **充满后换电池不会自动续充**：充满时 `exception` 被锁存，只有长按能清；主循环使能条件因此永久不成立。
   计划改为按原因码分级（充满类可自动清、故障类保持锁存），并在换电池沿复位估算状态。
2. **19 V 输入风扇转但不充电、27 V 正常**：待现场定位。嫌疑点：异常判据中的欠压区间疑似写反、
   PA1/PA2 分压系数与注释交叉、`CH224_ReadCurrent()` 失败时电流给定为 0。

**协议与代码质量**

3. `fw_update.c` 第二套分包协议未接入：`FW_Update_Process()` 无调用点，`CHARGER_UPDATE_START` /
   `BMS_UPDATE_START` 未在 `parse_command()` 注册，属死代码。
4. `parse_command()` 每条指令后 `HAL_Delay(100)`，连发多条指令会阻塞主循环（5 条 = 500 ms）。
5. APP 文本协议无帧头/长度/CRC/重传，误码会直接影响 `CHG_EN`、`ICTRL` 等充电参数。
6. Bootloader 中 `CMD_Fun_ACK` 递增 `NAK_count`、`CMD_Fun_NAK` 递增 `ACK_count`，与
   `Com_B_send_pack_wait_ack` 的判定相反，MCU 主动下发等 ACK 时会把成功判成失败。
7. `Pag_download_PC` 的 20 s 无操作超时只打印日志、不跳页；进入升级页后若上位机放弃，只能断电或发 `reset`。
8. `CMD_AskDevInfo` 在 MCU 侧被注释，上位机"获取设备信息"必然超时；`Boot_Cfg.Bootloader_permission`
   赋值后未被任何逻辑引用，上位机"请先解锁"提示是残留文案。

---

## 9. 参与成员
| 日期 | 内容 |
|---|---|
| 周正 | APP |
| 韦兴旺 | 0_Bootloader |
