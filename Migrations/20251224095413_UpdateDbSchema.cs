using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Scorer.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDbSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Matches_Admins_AdminId",
                table: "Matches");

            migrationBuilder.DropForeignKey(
                name: "FK_Matches_Games_Gameid1",
                table: "Matches");

            migrationBuilder.DropForeignKey(
                name: "FK_Matches_Tournaments_Tournamentid1",
                table: "Matches");

            migrationBuilder.DropForeignKey(
                name: "FK_Players_Admins_AdminId",
                table: "Players");

            migrationBuilder.DropForeignKey(
                name: "FK_Players_Games_Gameid",
                table: "Players");

            migrationBuilder.DropForeignKey(
                name: "FK_Players_Matches_Matchid",
                table: "Players");

            migrationBuilder.DropForeignKey(
                name: "FK_Players_Teams_TeamId",
                table: "Players");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScores_Admins_AdminId",
                table: "PlayerScores");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScores_Games_Gameid",
                table: "PlayerScores");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScores_Matches_MatchId",
                table: "PlayerScores");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScores_Players_PlayerId",
                table: "PlayerScores");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScores_Tournaments_TournamentId",
                table: "PlayerScores");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Admins_AdminId",
                table: "Teams");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Games_Gameid",
                table: "Teams");

            migrationBuilder.DropForeignKey(
                name: "FK_Teams_Matches_Matchid",
                table: "Teams");

            migrationBuilder.DropForeignKey(
                name: "FK_Tournaments_Games_GameId",
                table: "Tournaments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tournaments",
                table: "Tournaments");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Teams",
                table: "Teams");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PlayerScores",
                table: "PlayerScores");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Players",
                table: "Players");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Matches",
                table: "Matches");

            migrationBuilder.RenameTable(
                name: "Tournaments",
                newName: "Tournament");

            migrationBuilder.RenameTable(
                name: "Teams",
                newName: "Team");

            migrationBuilder.RenameTable(
                name: "PlayerScores",
                newName: "PlayerScore");

            migrationBuilder.RenameTable(
                name: "Players",
                newName: "Player");

            migrationBuilder.RenameTable(
                name: "Matches",
                newName: "Match");

            migrationBuilder.RenameIndex(
                name: "IX_Tournaments_GameId",
                table: "Tournament",
                newName: "IX_Tournament_GameId");

            migrationBuilder.RenameIndex(
                name: "IX_Teams_Matchid",
                table: "Team",
                newName: "IX_Team_Matchid");

            migrationBuilder.RenameIndex(
                name: "IX_Teams_Gameid",
                table: "Team",
                newName: "IX_Team_Gameid");

            migrationBuilder.RenameIndex(
                name: "IX_Teams_AdminId",
                table: "Team",
                newName: "IX_Team_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScores_TournamentId",
                table: "PlayerScore",
                newName: "IX_PlayerScore_TournamentId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScores_PlayerId",
                table: "PlayerScore",
                newName: "IX_PlayerScore_PlayerId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScores_MatchId",
                table: "PlayerScore",
                newName: "IX_PlayerScore_MatchId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScores_Gameid",
                table: "PlayerScore",
                newName: "IX_PlayerScore_Gameid");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScores_AdminId",
                table: "PlayerScore",
                newName: "IX_PlayerScore_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Players_TeamId",
                table: "Player",
                newName: "IX_Player_TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_Players_Matchid",
                table: "Player",
                newName: "IX_Player_Matchid");

            migrationBuilder.RenameIndex(
                name: "IX_Players_Gameid",
                table: "Player",
                newName: "IX_Player_Gameid");

            migrationBuilder.RenameIndex(
                name: "IX_Players_AdminId",
                table: "Player",
                newName: "IX_Player_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Matches_Tournamentid1",
                table: "Match",
                newName: "IX_Match_Tournamentid1");

            migrationBuilder.RenameIndex(
                name: "IX_Matches_Gameid1",
                table: "Match",
                newName: "IX_Match_Gameid1");

            migrationBuilder.RenameIndex(
                name: "IX_Matches_AdminId",
                table: "Match",
                newName: "IX_Match_AdminId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tournament",
                table: "Tournament",
                column: "Tournamentid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Team",
                table: "Team",
                column: "TeamId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PlayerScore",
                table: "PlayerScore",
                column: "PlayerScoreId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Player",
                table: "Player",
                column: "PlayerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Match",
                table: "Match",
                column: "Matchid");

            migrationBuilder.AddForeignKey(
                name: "FK_Match_Admins_AdminId",
                table: "Match",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Match_Games_Gameid1",
                table: "Match",
                column: "Gameid1",
                principalTable: "Games",
                principalColumn: "Gameid");

            migrationBuilder.AddForeignKey(
                name: "FK_Match_Tournament_Tournamentid1",
                table: "Match",
                column: "Tournamentid1",
                principalTable: "Tournament",
                principalColumn: "Tournamentid");

            migrationBuilder.AddForeignKey(
                name: "FK_Player_Admins_AdminId",
                table: "Player",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Player_Games_Gameid",
                table: "Player",
                column: "Gameid",
                principalTable: "Games",
                principalColumn: "Gameid");

            migrationBuilder.AddForeignKey(
                name: "FK_Player_Match_Matchid",
                table: "Player",
                column: "Matchid",
                principalTable: "Match",
                principalColumn: "Matchid");

            migrationBuilder.AddForeignKey(
                name: "FK_Player_Team_TeamId",
                table: "Player",
                column: "TeamId",
                principalTable: "Team",
                principalColumn: "TeamId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScore_Admins_AdminId",
                table: "PlayerScore",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScore_Games_Gameid",
                table: "PlayerScore",
                column: "Gameid",
                principalTable: "Games",
                principalColumn: "Gameid");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScore_Match_MatchId",
                table: "PlayerScore",
                column: "MatchId",
                principalTable: "Match",
                principalColumn: "Matchid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScore_Player_PlayerId",
                table: "PlayerScore",
                column: "PlayerId",
                principalTable: "Player",
                principalColumn: "PlayerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScore_Tournament_TournamentId",
                table: "PlayerScore",
                column: "TournamentId",
                principalTable: "Tournament",
                principalColumn: "Tournamentid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Team_Admins_AdminId",
                table: "Team",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Team_Games_Gameid",
                table: "Team",
                column: "Gameid",
                principalTable: "Games",
                principalColumn: "Gameid");

            migrationBuilder.AddForeignKey(
                name: "FK_Team_Match_Matchid",
                table: "Team",
                column: "Matchid",
                principalTable: "Match",
                principalColumn: "Matchid");

            migrationBuilder.AddForeignKey(
                name: "FK_Tournament_Games_GameId",
                table: "Tournament",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Gameid",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Match_Admins_AdminId",
                table: "Match");

            migrationBuilder.DropForeignKey(
                name: "FK_Match_Games_Gameid1",
                table: "Match");

            migrationBuilder.DropForeignKey(
                name: "FK_Match_Tournament_Tournamentid1",
                table: "Match");

            migrationBuilder.DropForeignKey(
                name: "FK_Player_Admins_AdminId",
                table: "Player");

            migrationBuilder.DropForeignKey(
                name: "FK_Player_Games_Gameid",
                table: "Player");

            migrationBuilder.DropForeignKey(
                name: "FK_Player_Match_Matchid",
                table: "Player");

            migrationBuilder.DropForeignKey(
                name: "FK_Player_Team_TeamId",
                table: "Player");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScore_Admins_AdminId",
                table: "PlayerScore");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScore_Games_Gameid",
                table: "PlayerScore");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScore_Match_MatchId",
                table: "PlayerScore");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScore_Player_PlayerId",
                table: "PlayerScore");

            migrationBuilder.DropForeignKey(
                name: "FK_PlayerScore_Tournament_TournamentId",
                table: "PlayerScore");

            migrationBuilder.DropForeignKey(
                name: "FK_Team_Admins_AdminId",
                table: "Team");

            migrationBuilder.DropForeignKey(
                name: "FK_Team_Games_Gameid",
                table: "Team");

            migrationBuilder.DropForeignKey(
                name: "FK_Team_Match_Matchid",
                table: "Team");

            migrationBuilder.DropForeignKey(
                name: "FK_Tournament_Games_GameId",
                table: "Tournament");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Tournament",
                table: "Tournament");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Team",
                table: "Team");

            migrationBuilder.DropPrimaryKey(
                name: "PK_PlayerScore",
                table: "PlayerScore");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Player",
                table: "Player");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Match",
                table: "Match");

            migrationBuilder.RenameTable(
                name: "Tournament",
                newName: "Tournaments");

            migrationBuilder.RenameTable(
                name: "Team",
                newName: "Teams");

            migrationBuilder.RenameTable(
                name: "PlayerScore",
                newName: "PlayerScores");

            migrationBuilder.RenameTable(
                name: "Player",
                newName: "Players");

            migrationBuilder.RenameTable(
                name: "Match",
                newName: "Matches");

            migrationBuilder.RenameIndex(
                name: "IX_Tournament_GameId",
                table: "Tournaments",
                newName: "IX_Tournaments_GameId");

            migrationBuilder.RenameIndex(
                name: "IX_Team_Matchid",
                table: "Teams",
                newName: "IX_Teams_Matchid");

            migrationBuilder.RenameIndex(
                name: "IX_Team_Gameid",
                table: "Teams",
                newName: "IX_Teams_Gameid");

            migrationBuilder.RenameIndex(
                name: "IX_Team_AdminId",
                table: "Teams",
                newName: "IX_Teams_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScore_TournamentId",
                table: "PlayerScores",
                newName: "IX_PlayerScores_TournamentId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScore_PlayerId",
                table: "PlayerScores",
                newName: "IX_PlayerScores_PlayerId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScore_MatchId",
                table: "PlayerScores",
                newName: "IX_PlayerScores_MatchId");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScore_Gameid",
                table: "PlayerScores",
                newName: "IX_PlayerScores_Gameid");

            migrationBuilder.RenameIndex(
                name: "IX_PlayerScore_AdminId",
                table: "PlayerScores",
                newName: "IX_PlayerScores_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Player_TeamId",
                table: "Players",
                newName: "IX_Players_TeamId");

            migrationBuilder.RenameIndex(
                name: "IX_Player_Matchid",
                table: "Players",
                newName: "IX_Players_Matchid");

            migrationBuilder.RenameIndex(
                name: "IX_Player_Gameid",
                table: "Players",
                newName: "IX_Players_Gameid");

            migrationBuilder.RenameIndex(
                name: "IX_Player_AdminId",
                table: "Players",
                newName: "IX_Players_AdminId");

            migrationBuilder.RenameIndex(
                name: "IX_Match_Tournamentid1",
                table: "Matches",
                newName: "IX_Matches_Tournamentid1");

            migrationBuilder.RenameIndex(
                name: "IX_Match_Gameid1",
                table: "Matches",
                newName: "IX_Matches_Gameid1");

            migrationBuilder.RenameIndex(
                name: "IX_Match_AdminId",
                table: "Matches",
                newName: "IX_Matches_AdminId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Tournaments",
                table: "Tournaments",
                column: "Tournamentid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Teams",
                table: "Teams",
                column: "TeamId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PlayerScores",
                table: "PlayerScores",
                column: "PlayerScoreId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Players",
                table: "Players",
                column: "PlayerId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Matches",
                table: "Matches",
                column: "Matchid");

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_Admins_AdminId",
                table: "Matches",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_Games_Gameid1",
                table: "Matches",
                column: "Gameid1",
                principalTable: "Games",
                principalColumn: "Gameid");

            migrationBuilder.AddForeignKey(
                name: "FK_Matches_Tournaments_Tournamentid1",
                table: "Matches",
                column: "Tournamentid1",
                principalTable: "Tournaments",
                principalColumn: "Tournamentid");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Admins_AdminId",
                table: "Players",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Games_Gameid",
                table: "Players",
                column: "Gameid",
                principalTable: "Games",
                principalColumn: "Gameid");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Matches_Matchid",
                table: "Players",
                column: "Matchid",
                principalTable: "Matches",
                principalColumn: "Matchid");

            migrationBuilder.AddForeignKey(
                name: "FK_Players_Teams_TeamId",
                table: "Players",
                column: "TeamId",
                principalTable: "Teams",
                principalColumn: "TeamId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScores_Admins_AdminId",
                table: "PlayerScores",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScores_Games_Gameid",
                table: "PlayerScores",
                column: "Gameid",
                principalTable: "Games",
                principalColumn: "Gameid");

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScores_Matches_MatchId",
                table: "PlayerScores",
                column: "MatchId",
                principalTable: "Matches",
                principalColumn: "Matchid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScores_Players_PlayerId",
                table: "PlayerScores",
                column: "PlayerId",
                principalTable: "Players",
                principalColumn: "PlayerId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PlayerScores_Tournaments_TournamentId",
                table: "PlayerScores",
                column: "TournamentId",
                principalTable: "Tournaments",
                principalColumn: "Tournamentid",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Admins_AdminId",
                table: "Teams",
                column: "AdminId",
                principalTable: "Admins",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Games_Gameid",
                table: "Teams",
                column: "Gameid",
                principalTable: "Games",
                principalColumn: "Gameid");

            migrationBuilder.AddForeignKey(
                name: "FK_Teams_Matches_Matchid",
                table: "Teams",
                column: "Matchid",
                principalTable: "Matches",
                principalColumn: "Matchid");

            migrationBuilder.AddForeignKey(
                name: "FK_Tournaments_Games_GameId",
                table: "Tournaments",
                column: "GameId",
                principalTable: "Games",
                principalColumn: "Gameid",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
