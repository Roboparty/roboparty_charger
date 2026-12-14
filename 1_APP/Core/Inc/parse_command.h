

#ifndef _PARSE_COMMAND_H_
#define _PARSE_COMMAND_H_
#include "main.h"
#define CFG_FLASH_ADDR   0x0800FC00   // ????????(STM32F103C8 64KB,?????? 0x0800FC00,??1KB)
#define CFG_MAGIC_NUMBER 0xAA55      // ????,????????
#define CFG_SAVE_BYTES   36
typedef struct {
    uint16_t magic;              // ??,??????????
    uint8_t  ictrl;              // ICTRL ??? (0-100)
    uint8_t  r;                  // R [0-100]
    uint8_t  g;                  // G [0-100]
    uint8_t  b;                  // B [0-100]
    uint8_t  chg_en;             // CHG_EN  (0/1)
    uint8_t  fan;                // FAN Speed
    char  str_sw_date[12];    // yyyy-mm-dd-A(/B/C)
    char  str_chrg_sn[16];    // Charge Brd SN
} ConfigData;

/* 上位机文本指令名（名称:值;），与 parse_command.c 中的字符串严格一致 */
#define CMD_ICTRL      "ICTRL"
#define CMD_RGB_R      "R"
#define CMD_RGB_G      "G"
#define CMD_RGB_B      "B"
#define CMD_FAN        "FAN"
#define CMD_CHG_EN     "CHG_EN"
#define CMD_SAVE       "SAVE"
#define CMD_CHRG_INFO  "CHRG_INFO"
#define CMD_SW_DATE    "SW_DATE"
#define CMD_CHRG_SN    "CHRG_SN"
#define CMD_BAT_INST   "BAT_INST"
#define CMD_IR_REC     "IR_REC"
#define CMD_BAT_SOC    "BAT_SOC"
#define CMD_BAT_SOH    "BAT_SOH"
#define CMD_BOOT       "BOOT"       /* BOOT:1; -> 置RAM标志并复位进入Bootloader */

#define CMD_BOOT_ACK   "BOOT:OK;"   /* 跳转前最后一条应答，随后串口静默 */
#define CMD_BOOT_ERR   "BOOT:ERR;"  /* 参数非法（只接受 1） */

extern ConfigData g_config;   // ????
extern int LoadConfigFromFlash(ConfigData *cfg);
extern void ApplyConfig(void);
extern void parse_command(const uint8_t *cmd, uint16_t len);

extern char strBmsSoc[6];
extern char strBmsSoh[6];
#endif