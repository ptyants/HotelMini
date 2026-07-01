using HotelMini.DTOs;
using HotelMini.Helpers;
using HotelMini.Models;

using Microsoft.Data.SqlClient;

namespace HotelMini.Repositories
{
    public class RoomRepository
    {
        public List<Room> GetAll()
        {
            List<Room> rooms = new();

            using var conn = DbHelper.GetConnection();

            conn.Open();

            string sql = @"
                SELECT *
                FROM Rooms
                WHERE IsDeleted = 0
            ";

            using var cmd =
                new SqlCommand(sql, conn);

            using var reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                rooms.Add(
                    new Room
                    {
                        RoomId = Convert.ToInt32(
                            reader["RoomId"]
                        ),

                        RoomCode =
                            reader["RoomCode"]
                            .ToString(),

                        RoomTypeId =
                            Convert.ToInt32(
                                reader["RoomTypeId"]
                            ),

                        FloorNumber =
                            Convert.ToInt32(
                                reader["FloorNumber"]
                            ),

                        ViewType =
                            reader["ViewType"]
                            .ToString(),

                        Status =
                            reader["Status"]
                            .ToString(),

                        IsDeleted =
                            Convert.ToBoolean(
                                reader["IsDeleted"]
                            ),

                        CreatedAt =
                            Convert.ToDateTime(
                                reader["CreatedAt"]
                            )
                    }
                );
            }

            return rooms;
        }

        public Room GetById(int id)
        {
            using var conn =
                DbHelper.GetConnection();

            conn.Open();

            string sql = @"
                SELECT *
                FROM Rooms
                WHERE
                    RoomId=@Id
                    AND IsDeleted = 0
            ";

            using var cmd =
                new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue(
                "@Id",
                id
            );

            using var reader =
                cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            return new Room
            {
                RoomId =
                    Convert.ToInt32(
                        reader["RoomId"]
                    ),

                RoomCode =
                    reader["RoomCode"]
                    .ToString(),

                RoomTypeId =
                    Convert.ToInt32(
                        reader["RoomTypeId"]
                    ),

                FloorNumber =
                    Convert.ToInt32(
                        reader["FloorNumber"]
                    ),

                ViewType =
                    reader["ViewType"]
                    .ToString(),

                Status =
                    reader["Status"]
                    .ToString(),

                IsDeleted =
                    Convert.ToBoolean(
                        reader["IsDeleted"]
                    ),

                CreatedAt =
                    Convert.ToDateTime(
                        reader["CreatedAt"]
                    )
            };
        }

        public void Create(CreateRoomDto dto)
        {
            using var conn =
                DbHelper.GetConnection();

            conn.Open();

            string sql = @"
                INSERT INTO Rooms
                (
                    RoomCode,
                    RoomTypeId,
                    FloorNumber,
                    ViewType,
                    Status
                )
                VALUES
                (
                    @RoomCode,
                    @RoomTypeId,
                    @FloorNumber,
                    @ViewType,
                    @Status
                )
            ";

            using var cmd =
                new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue(
                "@RoomCode",
                dto.RoomCode
            );

            cmd.Parameters.AddWithValue(
                "@RoomTypeId",
                dto.RoomTypeId
            );

            cmd.Parameters.AddWithValue(
                "@FloorNumber",
                dto.FloorNumber
            );

            cmd.Parameters.AddWithValue(
                "@ViewType",
                dto.ViewType
            );

            cmd.Parameters.AddWithValue(
                "@Status",
                dto.Status
            );

            cmd.ExecuteNonQuery();
        }

        public void Update(
            int id,
            UpdateRoomDto dto
        )
        {
            using var conn =
                DbHelper.GetConnection();

            conn.Open();

            string sql = @"
                UPDATE Rooms
                SET
                    RoomCode=@RoomCode,
                    RoomTypeId=@RoomTypeId,
                    FloorNumber=@FloorNumber,
                    ViewType=@ViewType,
                    Status=@Status
                WHERE RoomId=@Id
            ";

            using var cmd =
                new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue(
                "@Id",
                id
            );

            cmd.Parameters.AddWithValue(
                "@RoomCode",
                dto.RoomCode
            );

            cmd.Parameters.AddWithValue(
                "@RoomTypeId",
                dto.RoomTypeId
            );

            cmd.Parameters.AddWithValue(
                "@FloorNumber",
                dto.FloorNumber
            );

            cmd.Parameters.AddWithValue(
                "@ViewType",
                dto.ViewType
            );

            cmd.Parameters.AddWithValue(
                "@Status",
                dto.Status
            );

            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var conn =
                DbHelper.GetConnection();

            conn.Open();

            string sql = @"
                UPDATE Rooms
                SET IsDeleted = 1
                WHERE RoomId=@Id
            ";

            using var cmd =
                new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue(
                "@Id",
                id
            );

            cmd.ExecuteNonQuery();
        }
    }
}