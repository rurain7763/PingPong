using System.Threading.Tasks;

public class UserPlayDataTable : UserDataTable
{
    public override void Clear()
    {
        
    }

    public override bool IsValid()
    {
        return true;
    }

    public override Task<bool> IsValidAsync()
    {
        return Task.FromResult(true);
    }

    public override void Update()
    {
        
    }

    public override Task UpdateAsync()
    {
        return Task.CompletedTask;
    }

    public override void Upload()
    {

    }

    public override Task UploadAsync()
    {
        return Task.CompletedTask;
    }
}
