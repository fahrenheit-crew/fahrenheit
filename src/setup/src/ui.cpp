// SPDX-License-Identifier: LGPL-3.0-or-later
//
// This file is part of Fahrenheit, © 2023-2026 The Fahrenheit contributors.
// It is licensed to you under the GNU Lesser General Public License, version 3.0 or later. See COPYING, COPYING.LESSER.

#include <fhsetup.h>

// SDL3
#define WIN32_LEAN_AND_MEAN // SDL3 includes <windows.h>, suppress the unnecessary bits

#include <SDL3/SDL.h>
#include <SDL3/SDL_opengl.h>

// Win32
#include <pathcch.h>

// ImGui
#include <imgui.h>

inline FH_CHECK_RESULT g_check_vc_x86;  // The result of the last x86 VC++ Redistributable scan.
inline FH_CHECK_RESULT g_check_vc_x64;  // The result of the last x64 VC++ Redistributable scan.
inline FH_CHECK_RESULT g_check_net_x86; // The result of the last x86 .NET Runtime scan.
inline FH_CHECK_RESULT g_check_net_x64; // The result of the last x64 .NET Runtime scan.
inline FH_CHECK_RESULT g_check_game;    // The result of the game directory check, if any.

inline SDL_Window*   g_sdl_window_ptr; // The pointer to the main (and only) SDL window.
inline SDL_WindowID  g_sdl_window_id;  // The ID of the main (and only) SDL window.
inline SDL_GLContext g_sdl_context;    // The handle to the SDL OpenGL context.

const ImVec4 g_color_green = ImVec4(0.2f, 1.0f, 0.2f, 1.0f);
const ImVec4 g_color_red   = ImVec4(1.0f, 0.2f, 0.2f, 1.0f);

const SDL_DialogFileFilter g_dialog_filters[] = {
    { "Game Executables", "exe" }
};

// The folder select dialog callback.
static void SDLCALL setup_ui_dialog_cb(
    void*              userdata, // [in] An app-provided pointer, for the callback's use. Always NULL.
    const char* const* filelist, // [in] The file(s) chosen by the user.
    int                filter    // [in] Index of the filter the user selected. We ignore this.
) {
    if (filelist == nullptr) {
        fwprintf_s(stderr, L"Fault in dialog callback - %hs\n", SDL_GetError());
        return;
    }

    if (*filelist == nullptr) {
        fwprintf_s(stdout, L"No folder selected. The dialog was canceled.\n");
        return;
    }

    wchar_t path[MAX_PATH] = { 0 };

    if (MultiByteToWideChar(CP_UTF8, 0, *filelist, -1, path, MAX_PATH) == 0) {
        fwprintf_s(stderr, L"MultiByteToWideChar() failed with code 0x%X.\n", GetLastError());
        return;
    }

    HRESULT hr = PathCchRemoveFileSpec(path, MAX_PATH);
    if (hr != S_OK) {
        fwprintf_s(stderr, L"PathCchRemoveFileSpec() failed for path %s, error code: %X\n", path, hr);
        return;
    }

    g_check_game = setup_check_gamedir(path);
}

// Draws the status of a single prerequisite.
static void setup_ui_status(
    const char* label,       // [in] The name of the prerequisite.
    const char* status,      // [in] The status of the prerequisite.
    ImVec4      status_color // [in] The color to draw,
) {
    ImGui::Text       (label);
    ImGui::SameLine   (130);
    ImGui::TextColored(status_color, status);
}

// Draws the status of a single prerequisite based on a FH_CHECK_RESULT.
static void setup_ui_flag(
    const char*           label,       // [in] The name of the prerequisite.
          FH_CHECK_RESULT check_result // [in] The result of the check for the prerequisite.
) {
    bool is_success = check_result == SUCCESS;

    setup_ui_status(
        label,
        is_success ? "FOUND" : "NOT FOUND",
        is_success ? g_color_green : g_color_red
    );
}

void setup_ui_main() {
    ImGuiViewport* viewport = ImGui::GetMainViewport();
    ImGuiStyle&    style    = ImGui::GetStyle();

    ImGui::SetNextWindowPos (viewport->WorkPos);
    ImGui::SetNextWindowSize(viewport->WorkSize);

    if (!ImGui::Begin(
        "Fahrenheit Setup Helper",
        nullptr,
        ImGuiWindowFlags_NoDecoration
    )) {
        ImGui::End();
        return;
    }

    setup_ui_flag("VC++ x86:", g_check_vc_x86);
    setup_ui_flag("VC++ x64:", g_check_vc_x64);

    setup_ui_flag(".NET Runtime x86:", g_check_net_x86);
    setup_ui_flag(".NET Runtime x64:", g_check_net_x64);

    const char* game_label  = "Game:";
    const char* game_status = "NOT FOUND";

    switch (g_check_game) {
        case SUCCESS:        game_status = "ALL GOOD";           break;
        case MISSING_BIN:    game_status = "MISSING EXECUTABLE"; break;
        case INVALID_BIN:    game_status = "INVALID EXECUTABLE"; break;
        case MISSING_VBF:    game_status = "MISSING DATA";       break;
        case INTERNAL_ERROR: game_status = "INTERNAL ERROR";     break;
    }

    setup_ui_status(
        game_label,
        game_status,
        g_check_game == SUCCESS ? g_color_green : g_color_red
    );

    float  btn_size_x = 300 - style.WindowPadding.x * 2;
    float  btn_size_y = 26;
    ImVec2 btn_size   = ImVec2(btn_size_x, btn_size_y);

    if (ImGui::Button("Rescan", btn_size)) {
        setup_check_all();
    }

    if (ImGui::Button("Locate Game", btn_size)) {
        SDL_ShowOpenFileDialog(
            &setup_ui_dialog_cb,
            nullptr,
            g_sdl_window_ptr,
            g_dialog_filters,
            1,
            nullptr,
            false
        );
    }

    ImGui::End();
}
