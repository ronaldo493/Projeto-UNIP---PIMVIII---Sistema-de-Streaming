package com.pim8.musicplay

import android.os.Bundle
import android.text.Editable
import android.text.TextWatcher
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.EditText
import android.widget.Toast
import androidx.fragment.app.Fragment
import androidx.lifecycle.lifecycleScope
import androidx.navigation.fragment.findNavController
import androidx.recyclerview.widget.LinearLayoutManager
import androidx.recyclerview.widget.RecyclerView
import kotlinx.coroutines.launch

class HomeFragment : Fragment() {

    private lateinit var sessionManager: SessionManager

    // Adapters para as seções
    private lateinit var conteudoAdapter: ConteudoAdapter
    private lateinit var top10Adapter: ConteudoAdapter
    private lateinit var playlistAdapter: PlaylistAdapter

    override fun onCreateView(
        inflater: LayoutInflater, container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View? {
        return inflater.inflate(R.layout.fragment_home, container, false)
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        sessionManager = SessionManager(requireContext())

        // Configura as RecyclerViews
        setupConteudosRecyclerView(view)
        setupTop10ConteudosRecyclerView(view)
        setupPlaylistsRecyclerView(view)

        // Busca e exibe os dados da API
        fetchAndDisplayConteudos()
        fetchAndDisplayTop10Conteudos()
        fetchAndDisplayPlaylists()

        val searchEditText = view.findViewById<EditText>(R.id.et_search)
        searchEditText.addTextChangedListener(object : TextWatcher {
            override fun beforeTextChanged(s: CharSequence?, start: Int, count: Int, after: Int) {}

            override fun onTextChanged(s: CharSequence?, start: Int, before: Int, count: Int) {
                val query = s.toString()
                if (::conteudoAdapter.isInitialized) {
                    conteudoAdapter.filter.filter(query)
                }
                if (::top10Adapter.isInitialized) {
                    top10Adapter.filter.filter(query)
                }
                if (::playlistAdapter.isInitialized) {
                    playlistAdapter.filter.filter(query)
                }
            }

            override fun afterTextChanged(s: Editable?) {}
        })
    }

    private fun setupConteudosRecyclerView(view: View) {
        val rvConteudos = view.findViewById<RecyclerView>(R.id.rv_recent_songs)
        rvConteudos.layoutManager = LinearLayoutManager(requireContext(), LinearLayoutManager.HORIZONTAL, false)
    }

    private fun setupTop10ConteudosRecyclerView(view: View) {
        val rvTop10Songs = view.findViewById<RecyclerView>(R.id.rv_top_10_songs)
        rvTop10Songs.layoutManager = LinearLayoutManager(requireContext(), LinearLayoutManager.HORIZONTAL, false)
    }

    private fun setupPlaylistsRecyclerView(view: View) {
        val rvPopularPlaylists = view.findViewById<RecyclerView>(R.id.rv_popular_playlists)
        rvPopularPlaylists.layoutManager = LinearLayoutManager(requireContext(), LinearLayoutManager.HORIZONTAL, false)
    }

    private fun fetchAndDisplayConteudos() {
        lifecycleScope.launch {
            val token = sessionManager.fetchAuthToken()
            if (token == null) {
                Toast.makeText(requireContext(), "Faça login para ver o conteúdo", Toast.LENGTH_SHORT).show()
                return@launch
            }

            try {
                val response = RetrofitClient.instance.getConteudos("Bearer $token")
                if (response.isSuccessful) {
                    val conteudos = response.body()
                    if (!conteudos.isNullOrEmpty()) {
                        view?.findViewById<RecyclerView>(R.id.rv_recent_songs)?.let {
                            conteudoAdapter = ConteudoAdapter(conteudos.toMutableList()) { conteudo ->
                                val action = HomeFragmentDirections.actionHomeFragmentToNowPlayingFragment(conteudo)
                                findNavController().navigate(action)
                            }
                            it.adapter = conteudoAdapter
                        }
                    } else {
                        Toast.makeText(requireContext(), "Nenhuma música encontrada.", Toast.LENGTH_SHORT).show()
                    }
                } else {
                    Toast.makeText(requireContext(), "Erro ao buscar músicas.", Toast.LENGTH_SHORT).show()
                }
            } catch (e: Exception) {
                Toast.makeText(requireContext(), "Falha na conexão: ${e.message}", Toast.LENGTH_SHORT).show()
            }
        }
    }

    private fun fetchAndDisplayTop10Conteudos() {
        lifecycleScope.launch {
            val token = sessionManager.fetchAuthToken() ?: return@launch

            try {
                val response = RetrofitClient.instance.getTop10Conteudos("Bearer $token")
                if (response.isSuccessful) {
                    val conteudos = response.body()
                    if (!conteudos.isNullOrEmpty()) {
                        view?.findViewById<RecyclerView>(R.id.rv_top_10_songs)?.let {
                            top10Adapter = ConteudoAdapter(conteudos.toMutableList()) { conteudo ->
                                val action = HomeFragmentDirections.actionHomeFragmentToNowPlayingFragment(conteudo)
                                findNavController().navigate(action)
                            }
                            it.adapter = top10Adapter
                        }
                    }
                }
            } catch (e: Exception) {
                // Silently fail
            }
        }
    }

    private fun fetchAndDisplayPlaylists() {
        lifecycleScope.launch {
            val token = sessionManager.fetchAuthToken() ?: return@launch

            try {
                val response = RetrofitClient.instance.getPlaylists("Bearer $token")
                if (response.isSuccessful) {
                    val playlists = response.body()
                    if (!playlists.isNullOrEmpty()) {
                        view?.findViewById<RecyclerView>(R.id.rv_popular_playlists)?.let {
                            playlistAdapter = PlaylistAdapter(playlists.toMutableList()) { playlist ->
                                val action = HomeFragmentDirections.actionHomeFragmentToPlaylistFragment(playlist)
                                findNavController().navigate(action)
                            }
                            it.adapter = playlistAdapter
                        }
                    }
                } 
            } catch (e: Exception) {
                 // Silently fail
            }
        }
    }
}
