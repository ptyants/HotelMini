using ModelContextProtocol.Server;

using HotelMini.Repositories;

namespace HotelMini.MCP;

[McpServerToolType]
public class RoomTools
{
    private readonly RoomRepository _repo =
        new RoomRepository();

    [McpServerTool] 
    public object GetRooms() 
    { 
        return _repo.GetAll(); 
    }

    [McpServerTool]
    public object GetRoomDetail(int id) 
    { 
        return _repo.GetById(id); 
    }
}