namespace CameraLink.Sandbox;

public class SandboxData
{
	protected bool _isEmpty = false;
	
	internal SandboxData()
	{
	}

	protected void SetEmpty()
	{
		_isEmpty = true;
	}
	
	public bool IsEmpty => GetType() == typeof(SandboxData) || _isEmpty;
}