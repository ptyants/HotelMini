using HotelMini.DTOs;
using HotelMini.Helpers;
using HotelMini.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;


namespace HotelMini.Repositories
{
    public class RoomTypeRepository
    {
        public List<RoomType> GetAll()
        {
            List<RoomType> list =
                new List<RoomType>();

            using (SqlConnection conn =
                DbHelper.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT
                        rt.RoomTypeId,
                        rt.Name,
                        rt.Description,
                        rt.ThumbnailUrl,
                        rt.Amenities,
                        rt.BasePrice,
                        rt.MaxAdults,
                        rt.MaxChildren,

                        COUNT(r.RoomId)
                            AS TotalRooms,

                        SUM(
                            CASE
                                WHEN r.Status='Available'
                                THEN 1
                                ELSE 0
                            END
                        ) AS AvailableRooms

                    FROM RoomTypes rt

                    LEFT JOIN Rooms r
                        ON rt.RoomTypeId = r.RoomTypeId
                        AND r.IsDeleted = 0

                    GROUP BY
                        rt.RoomTypeId,
                        rt.Name,
                        rt.Description,
                        rt.ThumbnailUrl,
                        rt.Amenities,
                        rt.BasePrice,
                        rt.MaxAdults,
                        rt.MaxChildren
                ";

                SqlCommand cmd =
                    new SqlCommand(sql, conn);

                SqlDataReader reader =
                    cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new RoomType
                    {
                        RoomTypeId =
                            Convert.ToInt32(
                                reader["RoomTypeId"]
                            ),

                        Name =
                            reader["Name"]
                            .ToString(),

                        Description =
                            reader["Description"]
                            .ToString(),

                        ThumbnailUrl =
                            reader["ThumbnailUrl"]
                            .ToString(),

                        Amenities =
                            reader["Amenities"]
                            .ToString(),

                        BasePrice =
                            Convert.ToDecimal(
                                reader["BasePrice"]
                            ),

                        MaxAdults =
                            Convert.ToInt32(
                                reader["MaxAdults"]
                            ),

                        MaxChildren =
                            Convert.ToInt32(
                                reader["MaxChildren"]
                            ),

                        TotalRooms =
                            Convert.ToInt32(
                                reader["TotalRooms"]
                            ),

                        AvailableRooms =
                            Convert.ToInt32(
                                reader["AvailableRooms"]
                            )
                    });
                }
            }

            return list;
        }

        public void Update(
    int id,
    UpdateRoomTypeDto dto
)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        UPDATE RoomTypes
        SET
            Name=@Name,
            Description=@Description,
            ThumbnailUrl=@ThumbnailUrl,
            Amenities=@Amenities,
            BasePrice=@BasePrice,
            MaxAdults=@MaxAdults,
            MaxChildren=@MaxChildren
        WHERE RoomTypeId=@Id
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);
            command.Parameters.AddWithValue("@Name", dto.Name);
            command.Parameters.AddWithValue("@Description", dto.Description);
            command.Parameters.AddWithValue("@ThumbnailUrl", dto.ThumbnailUrl);
            command.Parameters.AddWithValue("@Amenities", dto.Amenities);
            command.Parameters.AddWithValue("@BasePrice", dto.BasePrice);
            command.Parameters.AddWithValue("@MaxAdults", dto.MaxAdults);
            command.Parameters.AddWithValue("@MaxChildren", dto.MaxChildren);

            command.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        DELETE FROM RoomTypes
        WHERE RoomTypeId=@Id
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Id", id);

            command.ExecuteNonQuery();
        }

        public void Create(
    CreateRoomTypeDto dto
)
        {
            using var connection =
                DbHelper.GetConnection();

            connection.Open();

            string query = @"
        INSERT INTO RoomTypes
        (
            Name,
            Description,
            ThumbnailUrl,
            Amenities,
            BasePrice,
            MaxAdults,
            MaxChildren
        )
        VALUES
        (
            @Name,
            @Description,
            @ThumbnailUrl,
            @Amenities,
            @BasePrice,
            @MaxAdults,
            @MaxChildren
        )
    ";

            using var command =
                new SqlCommand(query, connection);

            command.Parameters.AddWithValue(
                "@Name",
                dto.Name
            );

            command.Parameters.AddWithValue(
                "@Description",
                dto.Description
            );

            command.Parameters.AddWithValue(
                "@ThumbnailUrl",
                dto.ThumbnailUrl
            );

            command.Parameters.AddWithValue(
                "@Amenities",
                dto.Amenities
            );

            command.Parameters.AddWithValue(
                "@BasePrice",
                dto.BasePrice
            );

            command.Parameters.AddWithValue(
                "@MaxAdults",
                dto.MaxAdults
            );

            command.Parameters.AddWithValue(
                "@MaxChildren",
                dto.MaxChildren
            );

            command.ExecuteNonQuery();
        }
    }
}