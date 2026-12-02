# COMP2139 ICE2 recording checklist

Use this as rehearsal material. During recording, keep any notes off-screen. Record your camera, microphone and full screen with the computer clock visible. Make one continuous recording up to eight minutes. Use your student ID followed by `-video` as the filename.

## 0:00–0:35 · GitHub and introduction

- Open the private GitHub repository and its commit history. Show the separate **Lab 8** and **Lab 9** commits.
- Say your name, COMP2139 and your course section as shown in StuView.

## 0:35–4:20 · Running project

1. Run the project and select **Project**. Point to the navigation, search, project actions, and the task displayed in the project summary.
2. Choose **Create New Project**. Enter `Bingo26` for the name and description, today for Start Date, tomorrow for End Date, and **New** for Status. Save and point to the success message.
3. Choose **View Tasks** for Bingo26, then **Create New Task**. Enter `Bingo27` for both title and description. Save and show the success message.
4. Return to the project list and click **Edit** on Bingo26. Show the five fields. Change the description or status, keep the two dates, and save.
5. Search for `Bingo26` using the **Projects** dropdown. Show the matching row.
6. Open Bingo26’s task list. Click **Delete** for Bingo27, show the green task title and confirm. Return to Projects. Click **Delete** for Bingo26, show the blue project name and confirm.
7. Open **Details** for Campus Open House. Post two separate comments. Show both entries appearing while the details page stays open.
8. Enter `http://localhost:5091/does-not-exist` to show the custom **404** page.

## 4:20–7:40 · Rider walkthrough

| Show | What to explain |
| --- | --- |
| `Logs/log-YYYYMMDD.txt` | Serilog writes the HTTP GET, request path, status and elapsed time. |
| `Program.cs` | The areas route handles controllers in the ProjectManagement area. The default route handles Home and other non-area controllers. |
| `Areas/ProjectManagement/Controllers/ProjectController.cs` | Point to `_logger.LogInformation("Getting all projects.");` in Index. Show `async Task<IActionResult>` and `await _context.SaveChangesAsync();` in Create. The async calls let the server handle other requests while PostgreSQL works. |
| Same controller, above the class | `[Area("ProjectManagement")]` assigns the controller to the area. `[Route("[area]/[controller]/[action]")]` builds the URL from the area, controller and action. |
| Same controller, Search | `ViewBag.SearchString` passes the term to the view. `ViewData["IsSearch"]` tells the view to show the search-specific message. |
| `Areas/ProjectManagement/_ViewImports.cshtml` | Shares namespaces and enables MVC Tag Helpers in the area’s views. |
| `Views/Shared/_Layout.cshtml` | The layout renders `<partial name="_Header" />` and `<partial name="_Footer" />` around each view. |

## Before submitting

- Play back the entire recording and check the full screen, webcam, microphone and duration.
- Submit the video or an accessible video link and the private GitHub URL in Brightspace. Confirm that the professor has access to the repository.
