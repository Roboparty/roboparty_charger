/**********************************************************
* FIFO
**********************************************************/
#include "Com_B_Fifo_U1.h"

/**********************************************************
* Queue Init
**********************************************************/
void Com_B_Fifo_U1_Init(Com_B_Fifo_U1_t *Queue)
{
	Queue->busy = 0;
	Queue->rear = 0;
    Queue->front = Queue->rear;//初始化时队列头队列首相连
    Queue->count = 0;   //队列计数为0
}

/**********************************************************
* Queue In
* 数据进入队列
**********************************************************/
uint8_t Com_B_Fifo_U1_In(Com_B_Fifo_U1_t *Queue, uint8_t sdat)
{
	Queue->busy = 1;

    if((Queue->front == Queue->rear) && (Queue->count == Com_B_Fifo_U1_Size))
    {                    		//判断如果队列满了
        Queue->busy = 0;
		return Com_B_Fifo_U1_Full;    	//返回队列满的标志
    }
	else
    {                    // in
        Queue->dat[Queue->rear] = sdat;
        Queue->rear = (Queue->rear + 1) % Com_B_Fifo_U1_Size;
        Queue->count = Queue->count + 1;
		
		Queue->busy = 0;
        return Com_B_Fifo_U1_OperateOk;
    }
}

/**********************************************************
* Queue Out
**********************************************************/
uint8_t Com_B_Fifo_U1_Out(Com_B_Fifo_U1_t *Queue, uint8_t *sdat)
{
	uint16_t i = 0;
	while( Queue->busy )
	{
		i++;
		if(i > 20000)
			return Com_B_Fifo_U1_busy;
	}
	
	Queue->busy = 1;
	
	if( Queue->count > Com_B_Fifo_U1_Size )
	{
		Com_B_Fifo_U1_Init(Queue);
	}

    if((Queue->front == Queue->rear) && (Queue->count == 0))// empty
    {                    
		Queue->busy = 0;
        return Com_B_Fifo_U1_Empty;
    }
	else
    {                    // out
        *sdat = Queue->dat[Queue->front];
        Queue->front = (Queue->front + 1) % Com_B_Fifo_U1_Size;
        Queue->count = Queue->count - 1;
		Queue->busy = 0;
        return Com_B_Fifo_U1_OperateOk;
    }
}

