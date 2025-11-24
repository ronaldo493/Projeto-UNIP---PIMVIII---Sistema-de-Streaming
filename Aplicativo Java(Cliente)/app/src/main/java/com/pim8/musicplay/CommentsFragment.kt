package com.pim8.musicplay

import android.os.Bundle
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.Button
import android.widget.EditText
import android.widget.Toast
import androidx.fragment.app.Fragment
import androidx.lifecycle.lifecycleScope
import androidx.navigation.fragment.navArgs
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import kotlinx.coroutines.launch

class CommentsFragment : Fragment() {

    private lateinit var sessionManager: SessionManager
    private lateinit var commentAdapter: CommentAdapter
    private val args: CommentsFragmentArgs by navArgs()

    override fun onCreateView(
        inflater: LayoutInflater, container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View? {
        return inflater.inflate(R.layout.fragment_comments, container, false)
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        sessionManager = SessionManager(requireContext())

        setupRecyclerView(view)
        fetchComments()

        val sendButton = view.findViewById<Button>(R.id.send_comment_button)
        val commentEditText = view.findViewById<EditText>(R.id.comment_edit_text)

        sendButton.setOnClickListener {
            val commentText = commentEditText.text.toString()
            if (commentText.isNotBlank()) {
                postComment(commentText)
            }
        }
    }

    private fun setupRecyclerView(view: View) {
        val recyclerView = view.findViewById<RecyclerView>(R.id.comments_recycler_view)
        recyclerView.layoutManager = LinearLayoutManager(requireContext())
    }

    private fun fetchComments() {
        lifecycleScope.launch {
            val token = sessionManager.fetchAuthToken() ?: return@launch
            try {
                val response = RetrofitClient.instance.getPlaylistComments("Bearer $token", args.playlistId)
                if (response.isSuccessful) {
                    val comments = response.body() ?: emptyList()
                    commentAdapter = CommentAdapter(comments)
                    view?.findViewById<RecyclerView>(R.id.comments_recycler_view)?.adapter = commentAdapter
                } else {
                    Toast.makeText(requireContext(), "Erro ao buscar comentários.", Toast.LENGTH_SHORT).show()
                }
            } catch (e: Exception) {
                Toast.makeText(requireContext(), "Falha na conexão: ${e.message}", Toast.LENGTH_SHORT).show()
            }
        }
    }

    private fun postComment(text: String) {
        lifecycleScope.launch {
            val token = sessionManager.fetchAuthToken() ?: return@launch
            val user = sessionManager.fetchUserData() ?: return@launch

            val request = PostCommentRequest(
                playlistID = args.playlistId,
                usuarioID = user.id,
                texto = text,
                nomeUsuario = user.name
            )

            try {
                val response = RetrofitClient.instance.postPlaylistComment("Bearer $token", request)
                if (response.isSuccessful) {
                    fetchComments() // Refresh comments
                    view?.findViewById<EditText>(R.id.comment_edit_text)?.text?.clear()
                } else {
                    Toast.makeText(requireContext(), "Erro ao postar comentário.", Toast.LENGTH_SHORT).show()
                }
            } catch (e: Exception) {
                Toast.makeText(requireContext(), "Falha na conexão: ${e.message}", Toast.LENGTH_SHORT).show()
            }
        }
    }
}
