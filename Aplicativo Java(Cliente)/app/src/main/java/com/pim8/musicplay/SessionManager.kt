package com.pim8.musicplay

import android.content.Context
import android.content.SharedPreferences

class SessionManager(context: Context) {

    private var prefs: SharedPreferences = context.getSharedPreferences("MusicPlayApp", Context.MODE_PRIVATE)

    companion object {
        const val USER_TOKEN = "user_token"
        const val USER_ID = "user_id"
        const val USER_NAME = "user_name"
        const val USER_EMAIL = "user_email"
    }

    fun saveAuthToken(token: String) {
        val editor = prefs.edit()
        editor.putString(USER_TOKEN, token)
        editor.apply()
    }

    fun fetchAuthToken(): String? {
        return prefs.getString(USER_TOKEN, null)
    }

    fun saveUserData(user: User) {
        val editor = prefs.edit()
        editor.putInt(USER_ID, user.id)
        editor.putString(USER_NAME, user.name)
        editor.putString(USER_EMAIL, user.email)
        editor.apply()
    }

    fun fetchUserData(): User? {
        val id = prefs.getInt(USER_ID, -1)
        if (id == -1) {
            return null
        }
        return User(
            id = id,
            name = prefs.getString(USER_NAME, "")!!,
            email = prefs.getString(USER_EMAIL, "")!!
        )
    }

    fun clearData() {
        val editor = prefs.edit()
        editor.clear()
        editor.apply()
    }
}