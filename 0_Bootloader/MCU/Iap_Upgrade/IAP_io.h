#ifndef __IAP_io_h__
#define __IAP_io_h__

#include "stdint.h"

uint8_t COM_B_IAP_Begin_handler (uint8_t *Name, uint32_t Addr, uint32_t Size, uint16_t Crc);
uint8_t COM_B_IAP_data_handler (uint8_t *Name, uint32_t Addr, uint8_t *buff, uint32_t size);
uint8_t COM_B_IAP_End_handler (void);

void IAP_handler_write_test(void);

#endif




