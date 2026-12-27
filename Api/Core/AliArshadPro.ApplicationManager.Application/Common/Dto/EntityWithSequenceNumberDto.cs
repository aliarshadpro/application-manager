namespace AliArshadPro.ApplicationManager.Application.Common.Dto;

public class EntityWithSequenceNumberDto : EntityDto
{
    public uint SequenceNumber
    {
        get => field;
        set => field = value;
    } = 0!;
}