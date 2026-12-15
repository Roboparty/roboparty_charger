/**********************************************************
* FIFO
**********************************************************/
#include "Com_Fifo.h"

/**********************************************************
* Queue Init
**********************************************************/
void Com_FIFO_Init(Com_Fifo_t *Queue)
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
uint8_t Com_FIFO_In(Com_Fifo_t *Queue, uint8_t sdat)
{
	Queue->busy = 1;

    if((Queue->front == Queue->rear) && (Queue->count == Com_FIFO_Size))
    {                    		//判断如果队列满了
        Queue->busy = 0;
		return Com_FIFO_Full;    	//返回队列满的标志
    }
	else
    {                    // in
        Queue->dat[Queue->rear] = sdat;
        Queue->rear = (Queue->rear + 1) % Com_FIFO_Size;
        Queue->count = Queue->count + 1;
		
		Queue->busy = 0;
        return Com_FIFO_OperateOk;
    }
}

/**********************************************************
* Queue Out
**********************************************************/
uint8_t Com_FIFO_Out(Com_Fifo_t *Queue, uint8_t *sdat)
{
	uint16_t i = 0;
	while( Queue->busy )
	{
		i++;
		if(i > 20000)
			return Com_FIFO_busy;
	}
	
	Queue->busy = 1;
	
	if( Queue->count > Com_FIFO_Size )
	{
		Com_FIFO_Init(Queue);
	}

    if((Queue->front == Queue->rear) && (Queue->count == 0))// empty
    {                    
		Queue->busy = 0;
        return Com_FIFO_Empty;
    }
	else
    {                    // out
        *sdat = Queue->dat[Queue->front];
        Queue->front = (Queue->front + 1) % Com_FIFO_Size;
        Queue->count = Queue->count - 1;
		Queue->busy = 0;
        return Com_FIFO_OperateOk;
    }
}

