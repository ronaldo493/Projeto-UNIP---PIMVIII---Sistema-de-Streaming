package com.pim8.musicplay

import android.media.MediaPlayer
import android.os.Build
import android.os.Bundle
import android.os.Handler
import android.os.Looper
import android.util.Base64
import android.view.LayoutInflater
import android.view.View
import android.view.ViewGroup
import android.widget.ImageButton
import android.widget.ImageView
import android.widget.SeekBar
import android.widget.TextView
import android.widget.Toast
import androidx.fragment.app.Fragment
import androidx.lifecycle.lifecycleScope
import androidx.navigation.fragment.findNavController
import com.bumptech.glide.Glide
import kotlinx.coroutines.Dispatchers
import kotlinx.coroutines.launch
import kotlinx.coroutines.withContext
import java.io.File
import java.io.FileOutputStream
import java.net.URL
import java.util.concurrent.TimeUnit

class NowPlayingFragment : Fragment() {

    // --- Views ---
    private lateinit var playPauseButton: ImageButton
    private lateinit var nextButton: ImageButton
    private lateinit var previousButton: ImageButton
    private lateinit var seekBar: SeekBar
    private lateinit var currentTimeTextView: TextView
    private lateinit var totalTimeTextView: TextView
    private lateinit var songTitleTextView: TextView
    private lateinit var songArtistTextView: TextView
    private lateinit var albumArtImageView: ImageView

    // --- Player State ---
    private var mediaPlayer: MediaPlayer? = null
    private var isPlaying = false
    private var currentConteudo: Conteudo? = null
    private var playlist: List<Conteudo>? = null
    private var currentTrackIndex: Int = -1

    // --- Handler for UI updates ---
    private val handler = Handler(Looper.getMainLooper())
    private val updateSeekBarRunnable: Runnable = object : Runnable {
        override fun run() {
            mediaPlayer?.let {
                if (it.isPlaying) {
                    val currentPosition = it.currentPosition
                    seekBar.progress = currentPosition
                    currentTimeTextView.text = formatTime(currentPosition)
                    handler.postDelayed(this, 1000)
                }
            }
        }
    }

    // --- Lifecycle Methods ---
    override fun onCreateView(
        inflater: LayoutInflater, container: ViewGroup?,
        savedInstanceState: Bundle?
    ): View? {
        return inflater.inflate(R.layout.fragment_now_playing, container, false)
    }

    override fun onViewCreated(view: View, savedInstanceState: Bundle?) {
        super.onViewCreated(view, savedInstanceState)

        initializeViews(view)
        setupViewListeners()
        
        handleArguments()
    }

    override fun onStop() {
        super.onStop()
        handler.removeCallbacks(updateSeekBarRunnable)
        mediaPlayer?.release()
        mediaPlayer = null
    }

    // --- UI Setup ---
    private fun initializeViews(view: View) {
        playPauseButton = view.findViewById(R.id.play_pause_button)
        nextButton = view.findViewById(R.id.next_button)
        previousButton = view.findViewById(R.id.previous_button)
        seekBar = view.findViewById(R.id.seek_bar)
        currentTimeTextView = view.findViewById(R.id.current_time_text_view)
        totalTimeTextView = view.findViewById(R.id.total_time_text_view)
        songTitleTextView = view.findViewById(R.id.song_title_text_view)
        songArtistTextView = view.findViewById(R.id.song_artist_text_view)
        albumArtImageView = view.findViewById(R.id.album_art_image_view)
        playPauseButton.isEnabled = false
    }

    private fun setupViewListeners() {
        view?.findViewById<ImageButton>(R.id.close_button)?.setOnClickListener {
            findNavController().popBackStack()
        }

        playPauseButton.setOnClickListener { togglePlayPause() }
        nextButton.setOnClickListener { playNextTrack() }
        previousButton.setOnClickListener { playPreviousTrack() }

        seekBar.setOnSeekBarChangeListener(object : SeekBar.OnSeekBarChangeListener {
            override fun onProgressChanged(seekBar: SeekBar?, progress: Int, fromUser: Boolean) {
                if (fromUser) currentTimeTextView.text = formatTime(progress)
            }

            override fun onStartTrackingTouch(seekBar: SeekBar?) {
                handler.removeCallbacks(updateSeekBarRunnable)
            }

            override fun onStopTrackingTouch(seekBar: SeekBar?) {
                seekBar?.progress?.let { mediaPlayer?.seekTo(it) }
                if (mediaPlayer?.isPlaying == true) startSeekBarUpdate()
            }
        })
    }

    private fun handleArguments() {
        arguments?.let {
            currentConteudo = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
                it.getParcelable("conteudo", Conteudo::class.java)
            } else {
                @Suppress("DEPRECATION")
                it.getParcelable("conteudo")
            }

            val playlistArray = if (Build.VERSION.SDK_INT >= Build.VERSION_CODES.TIRAMISU) {
                 it.getParcelableArray("playlistConteudo", Conteudo::class.java)
            } else {
                @Suppress("DEPRECATION")
                it.getParcelableArray("playlistConteudo")
            }

            playlist = playlistArray?.filterIsInstance<Conteudo>()
            currentTrackIndex = it.getInt("currentTrackIndex", -1)
        }

        currentConteudo?.let { 
            updateTrackInfo(it)
            fetchAndPlayAudio(it.id)
        }
        updateNextPreviousButtons()
    }

    private fun updateTrackInfo(conteudo: Conteudo) {
        songTitleTextView.text = conteudo.titulo
        songArtistTextView.text = conteudo.nomeCriador
        updateAlbumArt(conteudo.imagem)
    }

    private fun updateAlbumArt(base64Image: String?) {
        if (base64Image != null) {
            val pureBase64 = if (base64Image.contains(",")) {
                base64Image.substring(base64Image.indexOf(",") + 1)
            } else {
                base64Image
            }

            try {
                val imageBytes = Base64.decode(pureBase64, Base64.DEFAULT)
                Glide.with(this)
                    .load(imageBytes)
                    .placeholder(R.drawable.transparent_placeholder)
                    .error(R.mipmap.ic_launcher)
                    .into(albumArtImageView)
            } catch (e: IllegalArgumentException) {
                albumArtImageView.setImageResource(R.mipmap.ic_launcher)
            }
        } else {
            albumArtImageView.setImageResource(R.mipmap.ic_launcher)
        }
    }
    
    // --- Player Logic ---
    private fun fetchAndPlayAudio(id: Int) {
        playPauseButton.isEnabled = false
        handler.removeCallbacks(updateSeekBarRunnable)
        mediaPlayer?.release()
        mediaPlayer = null

        lifecycleScope.launch(Dispatchers.IO) {
            try {
                val url = URL("http://10.0.2.2:5010/conteudo/conteudo/$id")
                val responseJson = url.readText()
                val base64Audio = extractBase64FromJson(responseJson)
                playAudio(base64Audio)
            } catch (e: Exception) {
                withContext(Dispatchers.Main) {
                    resetUiOnError()
                    Toast.makeText(context, "Erro de rede", Toast.LENGTH_SHORT).show()
                }
            }
        }
    }

    private suspend fun playAudio(base64Audio: String) {
        try {
            val audioData = Base64.decode(base64Audio, Base64.DEFAULT)
            val tempAudioFile = File.createTempFile("temp_audio", "mp3", requireContext().cacheDir)
            FileOutputStream(tempAudioFile).use { it.write(audioData) }

            withContext(Dispatchers.Main) {
                mediaPlayer = MediaPlayer().apply {
                    setDataSource(tempAudioFile.absolutePath)
                    prepareAsync()
                    setOnPreparedListener { player ->
                        playPauseButton.isEnabled = true
                        seekBar.max = player.duration
                        totalTimeTextView.text = formatTime(player.duration)
                        player.start()
                        this@NowPlayingFragment.isPlaying = true
                        playPauseButton.setImageResource(android.R.drawable.ic_media_pause)
                        startSeekBarUpdate()
                    }
                    setOnCompletionListener {
                        if (playlist != null && currentTrackIndex < playlist!!.size - 1) {
                            playNextTrack()
                        } else {
                            this@NowPlayingFragment.isPlaying = false
                            playPauseButton.setImageResource(android.R.drawable.ic_media_play)
                            seekBar.progress = 0
                            currentTimeTextView.text = formatTime(0)
                            handler.removeCallbacks(updateSeekBarRunnable)
                        }
                    }
                    setOnErrorListener { _, what, extra ->
                        resetUiOnError()
                        Toast.makeText(context, "Erro no player: $what, $extra", Toast.LENGTH_LONG).show()
                        true
                    }
                }
            }
        } catch (e: Exception) {
            withContext(Dispatchers.Main) { resetUiOnError() }
        }
    }

    private fun togglePlayPause() {
        mediaPlayer?.let {
            if (it.isPlaying) {
                it.pause()
                isPlaying = false
                playPauseButton.setImageResource(android.R.drawable.ic_media_play)
                handler.removeCallbacks(updateSeekBarRunnable)
            } else {
                it.start()
                isPlaying = true
                playPauseButton.setImageResource(android.R.drawable.ic_media_pause)
                startSeekBarUpdate()
            }
        } ?: currentConteudo?.let { fetchAndPlayAudio(it.id) }
    }

    private fun playNextTrack() {
        playlist?.let {
            if (currentTrackIndex < it.size - 1) {
                currentTrackIndex++
                currentConteudo = it[currentTrackIndex]
                currentConteudo?.let {
                    updateTrackInfo(it)
                    fetchAndPlayAudio(it.id)
                }
                updateNextPreviousButtons()
            }
        }
    }

    private fun playPreviousTrack() {
        playlist?.let {
            if (currentTrackIndex > 0) {
                currentTrackIndex--
                currentConteudo = it[currentTrackIndex]
                currentConteudo?.let {
                    updateTrackInfo(it)
                    fetchAndPlayAudio(it.id)
                }
                updateNextPreviousButtons()
            }
        }
    }

    private fun updateNextPreviousButtons() {
        previousButton.isEnabled = currentTrackIndex > 0
        nextButton.isEnabled = playlist != null && currentTrackIndex < playlist!!.size - 1
    }

    private fun startSeekBarUpdate() {
        handler.post(updateSeekBarRunnable)
    }

    private fun resetUiOnError() {
        mediaPlayer?.release()
        mediaPlayer = null
        isPlaying = false
        playPauseButton.isEnabled = true
        playPauseButton.setImageResource(android.R.drawable.ic_media_play)
        seekBar.progress = 0
        currentTimeTextView.text = formatTime(0)
        totalTimeTextView.text = formatTime(0)
    }

    // --- Utils ---
    private fun formatTime(milliseconds: Int): String {
        val minutes = TimeUnit.MILLISECONDS.toMinutes(milliseconds.toLong())
        val seconds = TimeUnit.MILLISECONDS.toSeconds(milliseconds.toLong()) - TimeUnit.MINUTES.toSeconds(minutes)
        return String.format("%02d:%02d", minutes, seconds)
    }

    private fun extractBase64FromJson(json: String): String {
        val key = "\"arquivo\":\"data:audio/mpeg;base64,"
        val startIndex = json.indexOf(key) + key.length
        val endIndex = json.indexOf("\"", startIndex)
        return json.substring(startIndex, endIndex)
    }
}
