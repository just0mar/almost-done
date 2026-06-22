using System;
using Microsoft.EntityFrameworkCore.Migrations;
using SportsPlatform.Auth.Core.Enums;

#nullable disable

namespace SportsPlatform.Auth.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("Npgsql:Enum:public.announcement_priority", "Normal,Important,Urgent")
                .Annotation("Npgsql:Enum:public.attendance_status", "Present,Absent,Late,Excused,Injured")
                .Annotation("Npgsql:Enum:public.auth_provider_type", "local,google,apple,microsoft,phone,magic_link")
                .Annotation("Npgsql:Enum:public.event_type", "Match,Training,Meeting,Test")
                .Annotation("Npgsql:Enum:public.invitation_status", "Pending,Accepted,Expired,Cancelled,Denied")
                .Annotation("Npgsql:Enum:public.membership_status", "Active,Revoked,Left")
                .Annotation("Npgsql:Enum:public.plan_visibility", "Draft,TeamVisible,PlayerAssigned")
                .Annotation("Npgsql:Enum:public.role_name_type", "Admin,ClubManager,TeamManager,Coach,TeamAnalyst,TeamDoctor,FitnessCoach,Player")
                .Annotation("Npgsql:PostgresExtension:citext", ",,");

            migrationBuilder.CreateTable(
                name: "conversation",
                columns: table => new
                {
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    is_group = table.Column<bool>(type: "boolean", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation", x => x.conversation_id);
                });

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    email = table.Column<string>(type: "citext", nullable: false),
                    username = table.Column<string>(type: "citext", nullable: true),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    phone_number = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    dob = table.Column<DateOnly>(type: "date", nullable: true),
                    bio = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    years_of_experience = table.Column<int>(type: "integer", nullable: true),
                    profile_image_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_admin = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "club",
                columns: table => new
                {
                    club_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    logo_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    location_latitude = table.Column<double>(type: "double precision", nullable: true),
                    location_longitude = table.Column<double>(type: "double precision", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_club", x => x.club_id);
                    table.ForeignKey(
                        name: "FK_club_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "conversation_participant",
                columns: table => new
                {
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    joined_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_conversation_participant", x => new { x.conversation_id, x.user_id });
                    table.ForeignKey(
                        name: "FK_conversation_participant_conversation_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversation",
                        principalColumn: "conversation_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_conversation_participant_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "message",
                columns: table => new
                {
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    conversation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    sender_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    sent_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    is_read = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    edited_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_deleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    message_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "text"),
                    media_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    media_file_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    location_latitude = table.Column<double>(type: "double precision", nullable: true),
                    location_longitude = table.Column<double>(type: "double precision", nullable: true),
                    location_label = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_message", x => x.message_id);
                    table.ForeignKey(
                        name: "FK_message_conversation_conversation_id",
                        column: x => x.conversation_id,
                        principalTable: "conversation",
                        principalColumn: "conversation_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_message_users_sender_user_id",
                        column: x => x.sender_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "player_profile",
                columns: table => new
                {
                    player_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    jersey_number = table.Column<int>(type: "integer", nullable: true),
                    height = table.Column<decimal>(type: "numeric", nullable: true),
                    weight = table.Column<decimal>(type: "numeric", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_profile", x => x.player_id);
                    table.ForeignKey(
                        name: "FK_player_profile_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "player_video",
                columns: table => new
                {
                    video_id = table.Column<Guid>(type: "uuid", nullable: false),
                    player_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    added_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    added_by_role = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    file_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    original_file_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    content_type = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    storage_path = table.Column<string>(type: "text", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_video", x => x.video_id);
                    table.ForeignKey(
                        name: "FK_player_video_users_added_by_user_id",
                        column: x => x.added_by_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_player_video_users_player_user_id",
                        column: x => x.player_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "refresh_token",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token = table.Column<string>(type: "text", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    revoked_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_refresh_token", x => x.id);
                    table.ForeignKey(
                        name: "FK_refresh_token_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "user_auth_provider",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    provider = table.Column<AuthProviderType>(type: "auth_provider_type", nullable: false),
                    provider_user_id = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    provider_identifier = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    password_hash = table.Column<string>(type: "text", nullable: true),
                    is_verified = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_user_auth_provider", x => x.id);
                    table.ForeignKey(
                        name: "FK_user_auth_provider_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "club_membership",
                columns: table => new
                {
                    club_membership_id = table.Column<Guid>(type: "uuid", nullable: false),
                    club_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<RoleNameType>(type: "role_name_type", nullable: false),
                    status = table.Column<MembershipStatus>(type: "membership_status", nullable: false),
                    invited_by = table.Column<Guid>(type: "uuid", nullable: true),
                    joined_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_club_membership", x => x.club_membership_id);
                    table.ForeignKey(
                        name: "FK_club_membership_club_club_id",
                        column: x => x.club_id,
                        principalTable: "club",
                        principalColumn: "club_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_club_membership_users_invited_by",
                        column: x => x.invited_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_club_membership_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "team",
                columns: table => new
                {
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    club_id = table.Column<Guid>(type: "uuid", nullable: true),
                    team_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    image_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    category_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_team", x => x.team_id);
                    table.ForeignKey(
                        name: "FK_team_club_club_id",
                        column: x => x.club_id,
                        principalTable: "club",
                        principalColumn: "club_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_team_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "message_reaction",
                columns: table => new
                {
                    reaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    emoji = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_message_reaction", x => x.reaction_id);
                    table.ForeignKey(
                        name: "FK_message_reaction_message_message_id",
                        column: x => x.message_id,
                        principalTable: "message",
                        principalColumn: "message_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_message_reaction_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "message_read_receipt",
                columns: table => new
                {
                    message_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    read_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_message_read_receipt", x => new { x.message_id, x.user_id });
                    table.ForeignKey(
                        name: "FK_message_read_receipt_message_message_id",
                        column: x => x.message_id,
                        principalTable: "message",
                        principalColumn: "message_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_message_read_receipt_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "announcement",
                columns: table => new
                {
                    announcement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    content = table.Column<string>(type: "text", nullable: false),
                    image_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    priority = table.Column<AnnouncementPriority>(type: "announcement_priority", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_announcement", x => x.announcement_id);
                    table.ForeignKey(
                        name: "FK_announcement_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_announcement_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "app_notification",
                columns: table => new
                {
                    notification_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recipient_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    actor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    club_id = table.Column<Guid>(type: "uuid", nullable: true),
                    team_id = table.Column<Guid>(type: "uuid", nullable: true),
                    type = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    priority = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    delivery_policy = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    body = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    target_type = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                    target_id = table.Column<Guid>(type: "uuid", nullable: true),
                    target_route = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    metadata_json = table.Column<string>(type: "jsonb", nullable: true),
                    unique_key = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    read_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    email_sent_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_app_notification", x => x.notification_id);
                    table.ForeignKey(
                        name: "FK_app_notification_club_club_id",
                        column: x => x.club_id,
                        principalTable: "club",
                        principalColumn: "club_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_app_notification_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_app_notification_users_actor_user_id",
                        column: x => x.actor_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_app_notification_users_recipient_user_id",
                        column: x => x.recipient_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "coaching_plan",
                columns: table => new
                {
                    plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    content = table.Column<string>(type: "text", nullable: false),
                    visibility = table.Column<PlanVisibility>(type: "plan_visibility", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coaching_plan", x => x.plan_id);
                    table.ForeignKey(
                        name: "FK_coaching_plan_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_coaching_plan_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "fitness_record",
                columns: table => new
                {
                    fitness_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    player_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fitness_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    test_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    height = table.Column<decimal>(type: "numeric", nullable: true),
                    weight = table.Column<decimal>(type: "numeric", nullable: true),
                    bmi = table.Column<decimal>(type: "numeric", nullable: true),
                    body_fat_pct = table.Column<decimal>(type: "numeric", nullable: true),
                    speed_test_result = table.Column<decimal>(type: "numeric", nullable: true),
                    endurance_score = table.Column<decimal>(type: "numeric", nullable: true),
                    custom_test_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    custom_test_result = table.Column<decimal>(type: "numeric", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_fitness_record", x => x.fitness_id);
                    table.ForeignKey(
                        name: "FK_fitness_record_player_profile_player_id",
                        column: x => x.player_id,
                        principalTable: "player_profile",
                        principalColumn: "player_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_fitness_record_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_fitness_record_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_fitness_record_users_fitness_user_id",
                        column: x => x.fitness_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_fitness_record_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "invitation",
                columns: table => new
                {
                    invitation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    token = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                    email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                    role = table.Column<RoleNameType>(type: "role_name_type", nullable: false),
                    club_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: true),
                    invited_by = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<InvitationStatus>(type: "invitation_status", nullable: false),
                    player_position = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    jersey_number = table.Column<int>(type: "integer", nullable: true),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    accepted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    accepted_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    resolved_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_invitation", x => x.invitation_id);
                    table.ForeignKey(
                        name: "FK_invitation_club_club_id",
                        column: x => x.club_id,
                        principalTable: "club",
                        principalColumn: "club_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_invitation_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_invitation_users_accepted_by_user_id",
                        column: x => x.accepted_by_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_invitation_users_invited_by",
                        column: x => x.invited_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "medical_record",
                columns: table => new
                {
                    record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    player_id = table.Column<Guid>(type: "uuid", nullable: false),
                    doctor_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    record_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    injury_type = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    diagnosis = table.Column<string>(type: "text", nullable: true),
                    expected_return_date = table.Column<DateOnly>(type: "date", nullable: true),
                    recovery_tips = table.Column<string>(type: "text", nullable: true),
                    is_cleared = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    updated_by = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medical_record", x => x.record_id);
                    table.ForeignKey(
                        name: "FK_medical_record_player_profile_player_id",
                        column: x => x.player_id,
                        principalTable: "player_profile",
                        principalColumn: "player_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_medical_record_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_medical_record_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_medical_record_users_doctor_user_id",
                        column: x => x.doctor_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_medical_record_users_updated_by",
                        column: x => x.updated_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "player_team",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    player_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    joined_date = table.Column<DateOnly>(type: "date", nullable: false),
                    left_date = table.Column<DateOnly>(type: "date", nullable: true),
                    is_current = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_team", x => x.id);
                    table.ForeignKey(
                        name: "FK_player_team_player_profile_player_id",
                        column: x => x.player_id,
                        principalTable: "player_profile",
                        principalColumn: "player_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_player_team_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "season",
                columns: table => new
                {
                    season_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: true),
                    label = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    is_current = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_season", x => x.season_id);
                    table.ForeignKey(
                        name: "FK_season_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_season_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "team_membership",
                columns: table => new
                {
                    team_membership_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<RoleNameType>(type: "role_name_type", nullable: false),
                    status = table.Column<MembershipStatus>(type: "membership_status", nullable: false),
                    invited_by = table.Column<Guid>(type: "uuid", nullable: true),
                    joined_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_team_membership", x => x.team_membership_id);
                    table.ForeignKey(
                        name: "FK_team_membership_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_team_membership_users_invited_by",
                        column: x => x.invited_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_team_membership_users_user_id",
                        column: x => x.user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "coaching_plan_document",
                columns: table => new
                {
                    document_id = table.Column<Guid>(type: "uuid", nullable: false),
                    plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    uploaded_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    original_file_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    content_type = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    uploaded_by_role = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    storage_path = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coaching_plan_document", x => x.document_id);
                    table.ForeignKey(
                        name: "FK_coaching_plan_document_coaching_plan_plan_id",
                        column: x => x.plan_id,
                        principalTable: "coaching_plan",
                        principalColumn: "plan_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_coaching_plan_document_users_uploaded_by_user_id",
                        column: x => x.uploaded_by_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "medical_document_request",
                columns: table => new
                {
                    request_id = table.Column<Guid>(type: "uuid", nullable: false),
                    record_id = table.Column<Guid>(type: "uuid", nullable: false),
                    document_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    note = table.Column<string>(type: "text", nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    requested_by = table.Column<Guid>(type: "uuid", nullable: false),
                    uploaded_by = table.Column<Guid>(type: "uuid", nullable: true),
                    original_file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    stored_file_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    content_type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    file_size_bytes = table.Column<long>(type: "bigint", nullable: true),
                    requested_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    uploaded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medical_document_request", x => x.request_id);
                    table.ForeignKey(
                        name: "FK_medical_document_request_medical_record_record_id",
                        column: x => x.record_id,
                        principalTable: "medical_record",
                        principalColumn: "record_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_medical_document_request_users_requested_by",
                        column: x => x.requested_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_medical_document_request_users_uploaded_by",
                        column: x => x.uploaded_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "event",
                columns: table => new
                {
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    season_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "text", nullable: true),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    location_latitude = table.Column<double>(type: "double precision", nullable: true),
                    location_longitude = table.Column<double>(type: "double precision", nullable: true),
                    start_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    end_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    event_type = table.Column<EventType>(type: "event_type", nullable: false),
                    timezone = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: "UTC"),
                    recurrence_rule = table.Column<string>(type: "text", nullable: true),
                    recurrence_end_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event", x => x.event_id);
                    table.ForeignKey(
                        name: "FK_event_season_season_id",
                        column: x => x.season_id,
                        principalTable: "season",
                        principalColumn: "season_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_event_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_event_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "attendance",
                columns: table => new
                {
                    attendance_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    instance_date = table.Column<DateOnly>(type: "date", nullable: false),
                    player_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_by_user_id = table.Column<Guid>(type: "uuid", nullable: true),
                    status = table.Column<AttendanceStatus>(type: "attendance_status", nullable: false),
                    recorded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    notes = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_attendance", x => x.attendance_id);
                    table.ForeignKey(
                        name: "FK_attendance_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_attendance_player_profile_player_id",
                        column: x => x.player_id,
                        principalTable: "player_profile",
                        principalColumn: "player_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_attendance_users_recorded_by_user_id",
                        column: x => x.recorded_by_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "coach_note",
                columns: table => new
                {
                    note_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    author_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    author_role = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    body = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coach_note", x => x.note_id);
                    table.ForeignKey(
                        name: "FK_coach_note_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_coach_note_users_author_user_id",
                        column: x => x.author_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "coaching_lineup",
                columns: table => new
                {
                    lineup_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    season_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    formation = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    game_model = table.Column<string>(type: "text", nullable: true),
                    tactical_notes = table.Column<string>(type: "text", nullable: true),
                    visibility = table.Column<PlanVisibility>(type: "plan_visibility", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coaching_lineup", x => x.lineup_id);
                    table.ForeignKey(
                        name: "FK_coaching_lineup_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_coaching_lineup_season_season_id",
                        column: x => x.season_id,
                        principalTable: "season",
                        principalColumn: "season_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_coaching_lineup_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_coaching_lineup_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "event_document",
                columns: table => new
                {
                    document_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    uploaded_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    file_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    original_file_name = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    content_type = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    uploaded_by_role = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    storage_path = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_document", x => x.document_id);
                    table.ForeignKey(
                        name: "FK_event_document_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_event_document_users_uploaded_by_user_id",
                        column: x => x.uploaded_by_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "event_exception",
                columns: table => new
                {
                    event_exception_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    original_date = table.Column<DateOnly>(type: "date", nullable: false),
                    new_start_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    new_end_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    is_cancelled = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    notes = table.Column<string>(type: "text", nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_exception", x => x.event_exception_id);
                    table.ForeignKey(
                        name: "FK_event_exception_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_event_exception_users_created_by",
                        column: x => x.created_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "event_plan",
                columns: table => new
                {
                    event_plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    linked_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_plan", x => x.event_plan_id);
                    table.ForeignKey(
                        name: "FK_event_plan_coaching_plan_plan_id",
                        column: x => x.plan_id,
                        principalTable: "coaching_plan",
                        principalColumn: "plan_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_event_plan_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_event_plan_users_linked_by_user_id",
                        column: x => x.linked_by_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "game_video",
                columns: table => new
                {
                    video_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    added_by_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    added_by_role = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    file_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    original_file_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    content_type = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    storage_path = table.Column<string>(type: "text", nullable: false),
                    deleted_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_game_video", x => x.video_id);
                    table.ForeignKey(
                        name: "FK_game_video_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_game_video_users_added_by_user_id",
                        column: x => x.added_by_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "match_stats",
                columns: table => new
                {
                    match_stats_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    season_id = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_by = table.Column<Guid>(type: "uuid", nullable: false),
                    opponent_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    team_score = table.Column<int>(type: "integer", nullable: true),
                    opponent_score = table.Column<int>(type: "integer", nullable: true),
                    result = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    venue = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    competition_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    possession_percent = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    total_goals = table.Column<int>(type: "integer", nullable: true),
                    total_assists = table.Column<int>(type: "integer", nullable: true),
                    shots_on_target = table.Column<int>(type: "integer", nullable: true),
                    total_shots = table.Column<int>(type: "integer", nullable: true),
                    passes_completed = table.Column<int>(type: "integer", nullable: true),
                    passes_attempted = table.Column<int>(type: "integer", nullable: true),
                    pass_accuracy = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    tackles = table.Column<int>(type: "integer", nullable: true),
                    interceptions = table.Column<int>(type: "integer", nullable: true),
                    yellow_cards = table.Column<int>(type: "integer", nullable: true),
                    red_cards = table.Column<int>(type: "integer", nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    category = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    granularity = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    game_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    matchup = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    two_pt_ma = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    three_pt_ma = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ft_ma = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    offensive_rebounds = table.Column<int>(type: "integer", nullable: true),
                    defensive_rebounds = table.Column<int>(type: "integer", nullable: true),
                    total_rebounds = table.Column<int>(type: "integer", nullable: true),
                    bb_assists = table.Column<int>(type: "integer", nullable: true),
                    turnovers = table.Column<int>(type: "integer", nullable: true),
                    steals = table.Column<int>(type: "integer", nullable: true),
                    blocks = table.Column<int>(type: "integer", nullable: true),
                    personal_fouls = table.Column<int>(type: "integer", nullable: true),
                    fouls_drawn = table.Column<int>(type: "integer", nullable: true),
                    efficiency = table.Column<int>(type: "integer", nullable: true),
                    points = table.Column<int>(type: "integer", nullable: true),
                    minutes = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    team_off_reb = table.Column<int>(type: "integer", nullable: true),
                    team_def_reb = table.Column<int>(type: "integer", nullable: true),
                    team_reb = table.Column<int>(type: "integer", nullable: true),
                    team_pf = table.Column<int>(type: "integer", nullable: true),
                    team_fd = table.Column<int>(type: "integer", nullable: true),
                    source_file = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    raw_pdf_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    raw_pdf_file_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                    raw_pdf_content_type = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    raw_pdf_size = table.Column<long>(type: "bigint", nullable: true),
                    raw_pdf_uploaded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    extracted_text = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_match_stats", x => x.match_stats_id);
                    table.ForeignKey(
                        name: "FK_match_stats_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_match_stats_season_season_id",
                        column: x => x.season_id,
                        principalTable: "season",
                        principalColumn: "season_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_match_stats_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_match_stats_users_recorded_by",
                        column: x => x.recorded_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "player_game_stats",
                columns: table => new
                {
                    stat_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    player_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: true),
                    recorded_by = table.Column<Guid>(type: "uuid", nullable: false),
                    match_date = table.Column<DateOnly>(type: "date", nullable: false),
                    opponent_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    minutes_played = table.Column<int>(type: "integer", nullable: true),
                    goals = table.Column<int>(type: "integer", nullable: true),
                    assists = table.Column<int>(type: "integer", nullable: true),
                    yellow_cards = table.Column<int>(type: "integer", nullable: true),
                    red_cards = table.Column<int>(type: "integer", nullable: true),
                    rating = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_game_stats", x => x.stat_id);
                    table.ForeignKey(
                        name: "FK_player_game_stats_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_player_game_stats_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_player_game_stats_users_player_user_id",
                        column: x => x.player_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_player_game_stats_users_recorded_by",
                        column: x => x.recorded_by,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "coaching_lineup_player",
                columns: table => new
                {
                    lineup_player_id = table.Column<Guid>(type: "uuid", nullable: false),
                    lineup_id = table.Column<Guid>(type: "uuid", nullable: false),
                    player_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    position = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    unit = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    instructions = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_coaching_lineup_player", x => x.lineup_player_id);
                    table.ForeignKey(
                        name: "FK_coaching_lineup_player_coaching_lineup_lineup_id",
                        column: x => x.lineup_id,
                        principalTable: "coaching_lineup",
                        principalColumn: "lineup_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_coaching_lineup_player_users_player_user_id",
                        column: x => x.player_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "match_stats_document",
                columns: table => new
                {
                    document_id = table.Column<Guid>(type: "uuid", nullable: false),
                    match_stats_id = table.Column<Guid>(type: "uuid", nullable: false),
                    pdf_type = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    storage_path = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    file_name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                    content_type = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    file_size = table.Column<long>(type: "bigint", nullable: false),
                    extracted_text = table.Column<string>(type: "text", nullable: true),
                    uploaded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_match_stats_document", x => x.document_id);
                    table.ForeignKey(
                        name: "FK_match_stats_document_match_stats_match_stats_id",
                        column: x => x.match_stats_id,
                        principalTable: "match_stats",
                        principalColumn: "match_stats_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "player_match_stats",
                columns: table => new
                {
                    player_match_stats_id = table.Column<Guid>(type: "uuid", nullable: false),
                    match_stats_id = table.Column<Guid>(type: "uuid", nullable: false),
                    team_id = table.Column<Guid>(type: "uuid", nullable: false),
                    event_id = table.Column<Guid>(type: "uuid", nullable: false),
                    season_id = table.Column<Guid>(type: "uuid", nullable: false),
                    player_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    minutes_played = table.Column<int>(type: "integer", nullable: true),
                    goals = table.Column<int>(type: "integer", nullable: true),
                    assists = table.Column<int>(type: "integer", nullable: true),
                    shots_on_target = table.Column<int>(type: "integer", nullable: true),
                    total_shots = table.Column<int>(type: "integer", nullable: true),
                    passes_completed = table.Column<int>(type: "integer", nullable: true),
                    passes_attempted = table.Column<int>(type: "integer", nullable: true),
                    pass_accuracy = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    tackles = table.Column<int>(type: "integer", nullable: true),
                    interceptions = table.Column<int>(type: "integer", nullable: true),
                    yellow_cards = table.Column<int>(type: "integer", nullable: true),
                    red_cards = table.Column<int>(type: "integer", nullable: true),
                    rating = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: true),
                    notes = table.Column<string>(type: "text", nullable: true),
                    granularity = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    row_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    status = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    player_no = table.Column<int>(type: "integer", nullable: true),
                    is_starter = table.Column<bool>(type: "boolean", nullable: true),
                    is_captain = table.Column<bool>(type: "boolean", nullable: true),
                    games_listed = table.Column<int>(type: "integer", nullable: true),
                    games_played = table.Column<int>(type: "integer", nullable: true),
                    starts = table.Column<int>(type: "integer", nullable: true),
                    bb_minutes = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    two_pt_ma = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    three_pt_ma = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ft_ma = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    offensive_rebounds = table.Column<int>(type: "integer", nullable: true),
                    defensive_rebounds = table.Column<int>(type: "integer", nullable: true),
                    total_rebounds = table.Column<int>(type: "integer", nullable: true),
                    bb_assists = table.Column<int>(type: "integer", nullable: true),
                    bb_turnovers = table.Column<int>(type: "integer", nullable: true),
                    bb_steals = table.Column<int>(type: "integer", nullable: true),
                    bb_blocks = table.Column<int>(type: "integer", nullable: true),
                    bb_personal_fouls = table.Column<int>(type: "integer", nullable: true),
                    bb_fouls_drawn = table.Column<int>(type: "integer", nullable: true),
                    bb_efficiency = table.Column<int>(type: "integer", nullable: true),
                    bb_points = table.Column<int>(type: "integer", nullable: true),
                    bb_team_off_reb = table.Column<int>(type: "integer", nullable: true),
                    bb_team_def_reb = table.Column<int>(type: "integer", nullable: true),
                    bb_team_reb = table.Column<int>(type: "integer", nullable: true),
                    bb_team_pf = table.Column<int>(type: "integer", nullable: true),
                    bb_team_fd = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_player_match_stats", x => x.player_match_stats_id);
                    table.ForeignKey(
                        name: "FK_player_match_stats_event_event_id",
                        column: x => x.event_id,
                        principalTable: "event",
                        principalColumn: "event_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_player_match_stats_match_stats_match_stats_id",
                        column: x => x.match_stats_id,
                        principalTable: "match_stats",
                        principalColumn: "match_stats_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_player_match_stats_season_season_id",
                        column: x => x.season_id,
                        principalTable: "season",
                        principalColumn: "season_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_player_match_stats_team_team_id",
                        column: x => x.team_id,
                        principalTable: "team",
                        principalColumn: "team_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_player_match_stats_users_player_user_id",
                        column: x => x.player_user_id,
                        principalTable: "users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_announcement_created_by",
                table: "announcement",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_announcement_team_id",
                table: "announcement",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "IX_app_notification_actor_user_id",
                table: "app_notification",
                column: "actor_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_app_notification_club_id",
                table: "app_notification",
                column: "club_id");

            migrationBuilder.CreateIndex(
                name: "IX_app_notification_recipient_user_id_created_at",
                table: "app_notification",
                columns: new[] { "recipient_user_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_app_notification_recipient_user_id_read_at",
                table: "app_notification",
                columns: new[] { "recipient_user_id", "read_at" });

            migrationBuilder.CreateIndex(
                name: "IX_app_notification_team_id",
                table: "app_notification",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "IX_app_notification_type",
                table: "app_notification",
                column: "type");

            migrationBuilder.CreateIndex(
                name: "IX_app_notification_unique_key",
                table: "app_notification",
                column: "unique_key",
                unique: true,
                filter: "unique_key IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_event_id_instance_date_player_id",
                table: "attendance",
                columns: new[] { "event_id", "instance_date", "player_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_attendance_player_id",
                table: "attendance",
                column: "player_id");

            migrationBuilder.CreateIndex(
                name: "IX_attendance_recorded_by_user_id",
                table: "attendance",
                column: "recorded_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_club_created_by",
                table: "club",
                column: "created_by",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_club_membership_club_id_user_id",
                table: "club_membership",
                columns: new[] { "club_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_club_membership_invited_by",
                table: "club_membership",
                column: "invited_by");

            migrationBuilder.CreateIndex(
                name: "IX_club_membership_user_id",
                table: "club_membership",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_coach_note_author_user_id",
                table: "coach_note",
                column: "author_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_coach_note_event_id",
                table: "coach_note",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "IX_coaching_lineup_created_by",
                table: "coaching_lineup",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_coaching_lineup_event_id",
                table: "coaching_lineup",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "IX_coaching_lineup_season_id",
                table: "coaching_lineup",
                column: "season_id");

            migrationBuilder.CreateIndex(
                name: "IX_coaching_lineup_team_id_event_id",
                table: "coaching_lineup",
                columns: new[] { "team_id", "event_id" });

            migrationBuilder.CreateIndex(
                name: "IX_coaching_lineup_player_lineup_id_player_user_id",
                table: "coaching_lineup_player",
                columns: new[] { "lineup_id", "player_user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_coaching_lineup_player_player_user_id",
                table: "coaching_lineup_player",
                column: "player_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_coaching_plan_created_by",
                table: "coaching_plan",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_coaching_plan_team_id",
                table: "coaching_plan",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "IX_coaching_plan_document_plan_id",
                table: "coaching_plan_document",
                column: "plan_id");

            migrationBuilder.CreateIndex(
                name: "IX_coaching_plan_document_uploaded_by_user_id",
                table: "coaching_plan_document",
                column: "uploaded_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_conversation_participant_user_id",
                table: "conversation_participant",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_event_created_by",
                table: "event",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_event_season_id",
                table: "event",
                column: "season_id");

            migrationBuilder.CreateIndex(
                name: "IX_event_team_id",
                table: "event",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "IX_event_document_event_id",
                table: "event_document",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "IX_event_document_uploaded_by_user_id",
                table: "event_document",
                column: "uploaded_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_event_exception_created_by",
                table: "event_exception",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_event_exception_event_id_original_date",
                table: "event_exception",
                columns: new[] { "event_id", "original_date" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_event_plan_event_id_plan_id",
                table: "event_plan",
                columns: new[] { "event_id", "plan_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_event_plan_linked_by_user_id",
                table: "event_plan",
                column: "linked_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_event_plan_plan_id",
                table: "event_plan",
                column: "plan_id");

            migrationBuilder.CreateIndex(
                name: "IX_fitness_record_created_by",
                table: "fitness_record",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_fitness_record_fitness_user_id",
                table: "fitness_record",
                column: "fitness_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_fitness_record_player_id",
                table: "fitness_record",
                column: "player_id");

            migrationBuilder.CreateIndex(
                name: "IX_fitness_record_team_id",
                table: "fitness_record",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "IX_fitness_record_updated_by",
                table: "fitness_record",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_game_video_added_by_user_id",
                table: "game_video",
                column: "added_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_game_video_event_id",
                table: "game_video",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_accepted_by_user_id",
                table: "invitation",
                column: "accepted_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_club_id",
                table: "invitation",
                column: "club_id");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_email",
                table: "invitation",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_invited_by",
                table: "invitation",
                column: "invited_by");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_team_id",
                table: "invitation",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "IX_invitation_token",
                table: "invitation",
                column: "token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_match_stats_event_id",
                table: "match_stats",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "IX_match_stats_recorded_by",
                table: "match_stats",
                column: "recorded_by");

            migrationBuilder.CreateIndex(
                name: "IX_match_stats_season_id",
                table: "match_stats",
                column: "season_id");

            migrationBuilder.CreateIndex(
                name: "IX_match_stats_team_id_event_id",
                table: "match_stats",
                columns: new[] { "team_id", "event_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_match_stats_team_id_season_id",
                table: "match_stats",
                columns: new[] { "team_id", "season_id" });

            migrationBuilder.CreateIndex(
                name: "IX_match_stats_document_match_stats_id_pdf_type",
                table: "match_stats_document",
                columns: new[] { "match_stats_id", "pdf_type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_medical_document_request_record_id",
                table: "medical_document_request",
                column: "record_id");

            migrationBuilder.CreateIndex(
                name: "IX_medical_document_request_requested_by",
                table: "medical_document_request",
                column: "requested_by");

            migrationBuilder.CreateIndex(
                name: "IX_medical_document_request_uploaded_by",
                table: "medical_document_request",
                column: "uploaded_by");

            migrationBuilder.CreateIndex(
                name: "IX_medical_record_created_by",
                table: "medical_record",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_medical_record_doctor_user_id",
                table: "medical_record",
                column: "doctor_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_medical_record_player_id",
                table: "medical_record",
                column: "player_id");

            migrationBuilder.CreateIndex(
                name: "IX_medical_record_team_id",
                table: "medical_record",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "IX_medical_record_updated_by",
                table: "medical_record",
                column: "updated_by");

            migrationBuilder.CreateIndex(
                name: "IX_message_conversation_id_sent_at",
                table: "message",
                columns: new[] { "conversation_id", "sent_at" });

            migrationBuilder.CreateIndex(
                name: "IX_message_sender_user_id",
                table: "message",
                column: "sender_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_message_reaction_message_id_user_id_emoji",
                table: "message_reaction",
                columns: new[] { "message_id", "user_id", "emoji" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_message_reaction_user_id",
                table: "message_reaction",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_message_read_receipt_user_id",
                table: "message_read_receipt",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_game_stats_event_id",
                table: "player_game_stats",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_game_stats_player_user_id_match_date",
                table: "player_game_stats",
                columns: new[] { "player_user_id", "match_date" });

            migrationBuilder.CreateIndex(
                name: "IX_player_game_stats_recorded_by",
                table: "player_game_stats",
                column: "recorded_by");

            migrationBuilder.CreateIndex(
                name: "IX_player_game_stats_team_id_match_date",
                table: "player_game_stats",
                columns: new[] { "team_id", "match_date" });

            migrationBuilder.CreateIndex(
                name: "IX_player_match_stats_event_id",
                table: "player_match_stats",
                column: "event_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_match_stats_match_stats_id_player_user_id",
                table: "player_match_stats",
                columns: new[] { "match_stats_id", "player_user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_player_match_stats_player_user_id",
                table: "player_match_stats",
                column: "player_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_match_stats_season_id",
                table: "player_match_stats",
                column: "season_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_match_stats_team_id_event_id",
                table: "player_match_stats",
                columns: new[] { "team_id", "event_id" });

            migrationBuilder.CreateIndex(
                name: "IX_player_match_stats_team_id_player_user_id",
                table: "player_match_stats",
                columns: new[] { "team_id", "player_user_id" });

            migrationBuilder.CreateIndex(
                name: "IX_player_profile_user_id",
                table: "player_profile",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_player_team_player_id",
                table: "player_team",
                column: "player_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_team_team_id",
                table: "player_team",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_video_added_by_user_id",
                table: "player_video",
                column: "added_by_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_video_player_user_id",
                table: "player_video",
                column: "player_user_id");

            migrationBuilder.CreateIndex(
                name: "IX_player_video_team_id",
                table: "player_video",
                column: "team_id");

            migrationBuilder.CreateIndex(
                name: "IX_refresh_token_user_id",
                table: "refresh_token",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_season_created_by",
                table: "season",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_season_team_id_label",
                table: "season",
                columns: new[] { "team_id", "label" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_team_club_id",
                table: "team",
                column: "club_id");

            migrationBuilder.CreateIndex(
                name: "IX_team_created_by",
                table: "team",
                column: "created_by");

            migrationBuilder.CreateIndex(
                name: "IX_team_membership_invited_by",
                table: "team_membership",
                column: "invited_by");

            migrationBuilder.CreateIndex(
                name: "IX_team_membership_team_id_user_id",
                table: "team_membership",
                columns: new[] { "team_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_team_membership_user_id",
                table: "team_membership",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_user_auth_provider_user_id",
                table: "user_auth_provider",
                column: "user_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "announcement");

            migrationBuilder.DropTable(
                name: "app_notification");

            migrationBuilder.DropTable(
                name: "attendance");

            migrationBuilder.DropTable(
                name: "club_membership");

            migrationBuilder.DropTable(
                name: "coach_note");

            migrationBuilder.DropTable(
                name: "coaching_lineup_player");

            migrationBuilder.DropTable(
                name: "coaching_plan_document");

            migrationBuilder.DropTable(
                name: "conversation_participant");

            migrationBuilder.DropTable(
                name: "event_document");

            migrationBuilder.DropTable(
                name: "event_exception");

            migrationBuilder.DropTable(
                name: "event_plan");

            migrationBuilder.DropTable(
                name: "fitness_record");

            migrationBuilder.DropTable(
                name: "game_video");

            migrationBuilder.DropTable(
                name: "invitation");

            migrationBuilder.DropTable(
                name: "match_stats_document");

            migrationBuilder.DropTable(
                name: "medical_document_request");

            migrationBuilder.DropTable(
                name: "message_reaction");

            migrationBuilder.DropTable(
                name: "message_read_receipt");

            migrationBuilder.DropTable(
                name: "player_game_stats");

            migrationBuilder.DropTable(
                name: "player_match_stats");

            migrationBuilder.DropTable(
                name: "player_team");

            migrationBuilder.DropTable(
                name: "player_video");

            migrationBuilder.DropTable(
                name: "refresh_token");

            migrationBuilder.DropTable(
                name: "team_membership");

            migrationBuilder.DropTable(
                name: "user_auth_provider");

            migrationBuilder.DropTable(
                name: "coaching_lineup");

            migrationBuilder.DropTable(
                name: "coaching_plan");

            migrationBuilder.DropTable(
                name: "medical_record");

            migrationBuilder.DropTable(
                name: "message");

            migrationBuilder.DropTable(
                name: "match_stats");

            migrationBuilder.DropTable(
                name: "player_profile");

            migrationBuilder.DropTable(
                name: "conversation");

            migrationBuilder.DropTable(
                name: "event");

            migrationBuilder.DropTable(
                name: "season");

            migrationBuilder.DropTable(
                name: "team");

            migrationBuilder.DropTable(
                name: "club");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
