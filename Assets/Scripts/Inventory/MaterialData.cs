
using UnityEngine;

[CreateAssetMenu(
	fileName = "MaterialData",
	menuName = "Game/Material Data"
)]
public class MaterialData : ScriptableObject
{
	[Header("Basic Information")]
	public string materialName;
	public string materialId;
	public Sprite icon;

	[TextArea]
	public string description;
}
