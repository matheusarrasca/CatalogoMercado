using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CatalogoMercado.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixColumnName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_name = 'AspNetUsers'
                          AND column_name = 'RefreshTokenExpirityTime'
                    ) AND NOT EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_name = 'AspNetUsers'
                          AND column_name = 'RefreshTokenExpiryTime'
                    ) THEN
                        ALTER TABLE "AspNetUsers"
                        RENAME COLUMN "RefreshTokenExpirityTime" TO "RefreshTokenExpiryTime";
                    ELSIF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_name = 'AspNetUsers'
                          AND column_name = 'RefreshTokenExpiryTime'
                    ) THEN
                        ALTER TABLE "AspNetUsers"
                        ADD COLUMN "RefreshTokenExpiryTime" timestamp with time zone NULL;
                    END IF;
                END $$;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DO $$
                BEGIN
                    IF EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_name = 'AspNetUsers'
                          AND column_name = 'RefreshTokenExpiryTime'
                    ) AND NOT EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_name = 'AspNetUsers'
                          AND column_name = 'RefreshTokenExpirityTime'
                    ) THEN
                        ALTER TABLE "AspNetUsers"
                        RENAME COLUMN "RefreshTokenExpiryTime" TO "RefreshTokenExpirityTime";
                    ELSIF NOT EXISTS (
                        SELECT 1 FROM information_schema.columns
                        WHERE table_name = 'AspNetUsers'
                          AND column_name = 'RefreshTokenExpirityTime'
                    ) THEN
                        ALTER TABLE "AspNetUsers"
                        ADD COLUMN "RefreshTokenExpirityTime" timestamp with time zone NOT NULL DEFAULT '-infinity';
                    END IF;
                END $$;
                """);
        }
    }
}
