using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomGenerate : MonoBehaviour
{
    public GameObject[] availableRooms;
    
    private List<GameObject> currentRooms;
    private float screenWidthInPoints;

    private void Start()
    {
        currentRooms = new List<GameObject>();

        float height = 3.0f * Camera.main.orthographicSize;
        screenWidthInPoints = height * Camera.main.aspect;
        StartCoroutine(GeneratorCheck());
    }

    void AddRoom(float farthestRoomEndX)
    {
        int randomRoomIndex = Random.Range(0, availableRooms.Length);
        GameObject room = (GameObject)Instantiate(availableRooms[randomRoomIndex]);
        float roomWidth = room.transform.Find("Floor").localScale.x;
        float roomCenter = farthestRoomEndX + roomWidth * 0.5f;
        room.transform.position = new Vector3(roomCenter, 0, 0);
        currentRooms.Add(room);
    }
    private void GenerateRoomIfRequired()
    {
        List<GameObject> roomsToRemove = new List<GameObject>();
        bool addRooms = true;
        float playerX = transform.position.x;
        float removeRoomX = playerX - screenWidthInPoints;
        float addRoomX = playerX + screenWidthInPoints;
        float farthestRoomEndX = 0;

        //foreach (var room in currentRooms)
        //{
        //    float roomWidth = room.transform.Find("Floor").localScale.x;
        //    float roomStartX = room.transform.position.x - (roomWidth * 0.5f);
        //    float roomEndX = roomStartX + roomWidth;
        //    if (roomStartX > addRoomX)
        //    {
        //        addRooms = false;
        //    }
        //    if (roomEndX < removeRoomX)
        //    {
        //        roomsToRemove.Add(room);
        //    }
        //    farthestRoomEndX = Mathf.Max(farthestRoomEndX, roomEndX);
        //}

        for (int i = 0; i < currentRooms.Count; i++)
        {
            GameObject room = currentRooms[i];
            float roomWidth = room.transform.Find("Floor").localScale.x;
            float roomStartX = room.transform.position.x - (roomWidth * 0.5f);
            float roomEndX = roomStartX + roomWidth;
            if (roomStartX > addRoomX)
            {
                addRooms = false;
            }
            if (roomEndX < removeRoomX)
            {
                roomsToRemove.Add(room);
            }
            farthestRoomEndX = Mathf.Max(farthestRoomEndX, roomEndX);
        }

        //foreach (var room in roomsToRemove)
        //{
        //    currentRooms.Remove(room);
        //    Destroy(room);
        //}

        for (int i = 0; i < roomsToRemove.Count; i++)
        {
            GameObject room = roomsToRemove[i];
            currentRooms.Remove(room);
            Destroy(room);
        }

        if (addRooms)
        {
            AddRoom(farthestRoomEndX);
        }
    }
    private IEnumerator GeneratorCheck()
    {
        while (true)
        {
            GenerateRoomIfRequired();
            yield return new WaitForSeconds(0.15f);
        }
    }
}
