package com.pim8.musicplay

import android.os.Bundle
import android.os.Parcelable
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.Button
import android.widget.ImageView
import android.widget.TextView
import android.widget.Toast
import androidx.fragment.app.Fragment
import androidx.lifecycle.lifecycleScope
import androidx.navigation.fragment.findNavController
import androidx.navigation.fragment.navArgs
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import com.bumptech.glide.Glide
import com.google.android.material.appbar.CollapsingToolbarLayout
import com.google.android.material.floatingactionbutton.FloatingActionButton
import kotlinx.coroutines.launch

class PlaylistFragment : Fragment() {

    private val args: PlaylistFragmentArgs by navArgs()
    private lateinit var playlist: Playlist
    private lateinit var sessionManager: SessionManager
    private lateinit var tracksRecyclerView: RecyclerView
    private lateinit var adapter: ConteudoTrackAdapter
    private var playlistDetails: PlaylistDetails? = null

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)
        sessionManager = SessionManager(requireContext())

        val playlistArg = args.playlist
        if (playlistArg == null) {
            Toast.makeText(requireContext(), "Playlist não encontrada.", Toast.LENGTH_SHORT).show()
            findNavController().popBackStack()
            return
        }
        playlist = playlistArg
    }

    override fun onCreateView(
        inflater: LayoutInflater,
        container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View? {
        if (!::playlist.isInitialized) return null
        return inflater.inflate(R.layout.fragment_playlist, container, false)
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        val collapsingToolbar: CollapsingToolbarLayout = view.findViewById(R.id.collapsing_toolbar)
        val playlistCoverImageView: ImageView = view.findViewById(R.id.playlist_cover_image_view)
        tracksRecyclerView = view.findViewById(R.id.tracks_recycler_view)
        val playFab: FloatingActionButton = view.findViewById(R.id.play_fab)
        val commentsButton: Button = view.findViewById(R.id.comments_button)

        collapsingToolbar.title = playlist.nome

        Glide.with(this)
            .load(playlist.fotoPLaylist)
            .into(playlistCoverImageView)

        tracksRecyclerView.layoutManager = LinearLayoutManager(requireContext())

        fetchPlaylistDetails()

        playFab.setOnClickListener {
            playlistDetails?.musicas?.firstOrNull()?.let { firstTrack ->
                val action = PlaylistFragmentDirections.actionPlaylistFragmentToNowPlayingFragment(
                    firstTrack,
                    playlistDetails?.musicas?.toTypedArray(),
                    0
                )
                findNavController().navigate(action)
            }
        }

        commentsButton.setOnClickListener {
            val action = PlaylistFragmentDirections.actionPlaylistFragmentToCommentsFragment(playlist.id)
            findNavController().navigate(action)
        }
    }

    private fun fetchPlaylistDetails() {
        lifecycleScope.launch {
            val token = sessionManager.fetchAuthToken() ?: return@launch

            try {
                val response = RetrofitClient.instance.getPlaylistDetails("Bearer $token", playlist.id)
                if (response.isSuccessful) {
                    response.body()?.let {
                        playlistDetails = it
                        updateUiWithDetails(it)
                    }
                } else {
                    Toast.makeText(requireContext(), "Erro ao carregar detalhes da playlist.", Toast.LENGTH_SHORT).show()
                }
            } catch (e: Exception) {
                Toast.makeText(requireContext(), "Falha na conexão: ${e.message}", Toast.LENGTH_SHORT).show()
            }
        }
    }

    private fun updateUiWithDetails(details: PlaylistDetails) {
        view?.findViewById<TextView>(R.id.playlist_user_text_view)?.text = details.nomeCriador
        adapter = ConteudoTrackAdapter(details.musicas) { conteudo ->
            val index = details.musicas.indexOf(conteudo)
            val action = PlaylistFragmentDirections.actionPlaylistFragmentToNowPlayingFragment(
                conteudo,
                details.musicas.toTypedArray(),
                index
            )
            findNavController().navigate(action)
        }
        tracksRecyclerView.adapter = adapter
    }
}
