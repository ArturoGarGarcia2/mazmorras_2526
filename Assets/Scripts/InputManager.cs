using UnityEngine;
using TMPro;

public class InputManager : MonoBehaviour
{
    [SerializeField] private TMP_InputField inputDunX;
    [SerializeField] private TMP_InputField inputDunY;
    [SerializeField] private TMP_InputField inputNRoom;
    [SerializeField] private TMP_InputField inputIniPos;

    [SerializeField] private TextMeshProUGUI txtError;

    [SerializeField] private GameObject canvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inputDunX.contentType = TMP_InputField.ContentType.IntegerNumber;
        inputDunY.contentType = TMP_InputField.ContentType.IntegerNumber;
        inputNRoom.contentType = TMP_InputField.ContentType.IntegerNumber;
        inputIniPos.contentType = TMP_InputField.ContentType.IntegerNumber;
    }

    // Update is called once per frame
    public void GenerateDungeon()
    {
        int errorValue = 0;

        int dunX, dunY, nRoom, iniPos;

        bool dunXOk = int.TryParse(inputDunX.text, out dunX);
        bool dunYOk = int.TryParse(inputDunY.text, out dunY);
        bool nRoomOk = int.TryParse(inputNRoom.text, out nRoom);
        bool iniPosOk = int.TryParse(inputIniPos.text, out iniPos);

        if( !dunXOk || !dunYOk || !nRoomOk || !iniPosOk ) errorValue += 1;

        if( iniPos < 0 || iniPos >= dunX * dunY ) errorValue += 2;
        if( nRoom <= 0 || nRoom > dunX * dunY ) errorValue += 4;

        switch (errorValue)
        {
            //(dunX*dunY)-1
            //dunX*dunY
            case 1: txtError.text = @$"- Uno de los campos de texto está mal."; break;
            case 2: txtError.text = @$"- La posición inicial debe estar entre 0 y {(dunX*dunY)-1}."; break;
            case 3: txtError.text = @$"- Uno de los campos de texto está mal.
            - La posición inicial debe estar entre 0 y {(dunX*dunY)-1}."; break;
            case 4: txtError.text = @$"- El número de habitaciones debe estar entre 1 y {dunX*dunY}."; break;
            case 5: txtError.text = @$"- Uno de los campos de texto está mal.
            - El número de habitaciones debe estar entre 1 y {dunX*dunY}."; break;
            case 6: txtError.text = @$"- La posición inicial debe estar entre 0 y {(dunX*dunY)-1}.
            - El número de habitaciones debe estar entre 1 y {dunX*dunY}."; break;
            case 7: txtError.text = @$"- Uno de los campos de texto está mal.
            - La posición inicial debe estar entre 0 y {(dunX*dunY)-1}.
            - El número de habitaciones debe estar entre 1 y {dunX*dunY}."; break;
            case 0:
                {
                    MapGenerator.instance.SetSize(new Vector2Int(dunX,dunY));
                    MapGenerator.instance.SetNRooms(nRoom);
                    MapGenerator.instance.SetInitPos(iniPos);

                    MapGenerator.instance.MazeGenerator();

                    canvas.SetActive(false);
                }
                break;
            default: break;
        }
    }
}