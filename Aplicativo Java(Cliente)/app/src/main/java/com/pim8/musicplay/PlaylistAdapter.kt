package com.pim8.musicplay

import android.graphics.BitmapFactory
import android.util.Base64
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.Filter
import android.widget.Filterable
import android.widget.ImageView
import android.widget.TextView
import androidx.recyclerview.widget.RecyclerView

class PlaylistAdapter(
    private var playlists: MutableList<Playlist>,
    private val onItemClicked: (Playlist) -> Unit
) : RecyclerView.Adapter<PlaylistAdapter.PlaylistViewHolder>(), Filterable {

    private var playlistsFull: List<Playlist> = playlists.toList()

    override fun onCreateViewHolder(parent: ViewGroup, viewType: Int): PlaylistViewHolder {
        val view = LayoutInflater.from(parent.context).inflate(R.layout.item_playlist, parent, false)
        return PlaylistViewHolder(view)
    }

    override fun onBindViewHolder(holder: PlaylistViewHolder, position: Int) {
        val playlist = playlists[position]
        holder.bind(playlist, onItemClicked)
    }

    override fun getItemCount(): Int = playlists.size

    override fun getFilter(): Filter {
        return object : Filter() {
            override fun performFiltering(constraint: CharSequence?): FilterResults {
                val filteredList = mutableListOf<Playlist>()
                if (constraint.isNullOrEmpty()) {
                    filteredList.addAll(playlistsFull)
                } else {
                    val filterPattern = constraint.toString().lowercase().trim()
                    for (item in playlistsFull) {
                        if (item.nome.lowercase().contains(filterPattern)) {
                            filteredList.add(item)
                        }
                    }
                }
                val results = FilterResults()
                results.values = filteredList
                return results
            }

            override fun publishResults(constraint: CharSequence?, results: FilterResults?) {
                playlists.clear()
                playlists.addAll(results?.values as List<Playlist>)
                notifyDataSetChanged()
            }
        }
    }

    class PlaylistViewHolder(itemView: View) : RecyclerView.ViewHolder(itemView) {
        private val playlistImage: ImageView = itemView.findViewById(R.id.playlist_image)
        private val playlistTitle: TextView = itemView.findViewById(R.id.playlist_title)
        private val playlistUser: TextView = itemView.findViewById(R.id.playlist_user)

        fun bind(playlist: Playlist, onItemClicked: (Playlist) -> Unit) {
            playlistTitle.text = playlist.nome
            playlistUser.text = "Usuário: ${playlist.usuarioID}"

            try {
                val imageBytes = Base64.decode(playlist.fotoPLaylist.substringAfter(","), Base64.DEFAULT)
                val decodedImage = BitmapFactory.decodeByteArray(imageBytes, 0, imageBytes.size)
                playlistImage.setImageBitmap(decodedImage)
            } catch (e: Exception) {
                playlistImage.setImageResource(R.drawable.ic_album_placeholder)
            }

            itemView.setOnClickListener { onItemClicked(playlist) }
        }
    }
}
