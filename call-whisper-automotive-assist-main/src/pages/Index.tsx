import React, { useEffect, useRef, useState } from "react";
import { CustomerProfile } from "@/components/CustomerProfile";
import { PreviousCallsRecommendations } from "@/components/PreviousCallsRecommendations";
import { MoodDetection } from "@/components/MoodDetection";
import { LiveTalkSuggestions } from "@/components/LiveTalkSuggestions";
import { QuestionAssistant } from "@/components/QuestionAssistant";
import {
  Container,
  Typography,
  Box,
  Divider,
  Paper,
  Alert,
} from '@mui/material';
import { Headphones as HeadphonesIcon } from '@mui/icons-material';
import AudioRecorder from '@/components/AudioRecorder';
import TranscriptionList from '@/components/TranscriptionList';
import FileUpload from '@/components/FileUpload';


const Index = () => {

  // State and Refs from Old Code
  const [isRecording, setIsRecording] = useState(false);
  const [transcriptions, setTranscriptions] = useState([]);
  const [connectionError, setConnectionError] = useState(null);
  const mediaStreamRef = useRef(null);
  const audioContextRef = useRef(null);
  const processorRef = useRef(null);
  const websocketRef = useRef(null);
  const statusRef = useRef("idle");

  // API URL from Environment
  const apiUrl = import.meta.env.VITE_API_URL;
  console.log("API: ", apiUrl);

  // Start Recording Function
  const startRecording = async () => {
    try {
      const stream = await navigator.mediaDevices.getUserMedia({ audio: true });
      mediaStreamRef.current = stream;

      // Set up audio context and processor
      const audioContext = new AudioContext();
      audioContextRef.current = audioContext;

      const source = audioContext.createMediaStreamSource(stream);
      const processor = audioContext.createScriptProcessor(4096, 1, 1);
      processorRef.current = processor;

      // WebSocket Connection
      const websocket = new WebSocket(apiUrl + "/transcribe");
      websocketRef.current = websocket;

      websocket.onopen = () => {
        console.log("WebSocket connection established.");
        setConnectionError(null);
      };

      websocket.onerror = (error) => {
        console.error("WebSocket error:", error);
        setConnectionError("WebSocket connection failed. Check your API.");
      };

      processor.onaudioprocess = (event) => {
        if (websocket.readyState === WebSocket.OPEN) {
          const inputData = event.inputBuffer.getChannelData(0);
          websocket.send(inputData);
        }
      };

      source.connect(processor);
      processor.connect(audioContext.destination);

      setIsRecording(true);
      statusRef.current = "recording";
    } catch (error) {
      console.error("Error starting recording:", error);
      setConnectionError("Failed to access the microphone.");
    }
  };

  // Stop Recording Function
  const stopRecording = () => {
    if (mediaStreamRef.current) {
      mediaStreamRef.current.getTracks().forEach((track) => track.stop());
      mediaStreamRef.current = null;
    }

    if (audioContextRef.current) {
      audioContextRef.current.close();
      audioContextRef.current = null;
    }

    if (processorRef.current) {
      processorRef.current.disconnect();
      processorRef.current = null;
    }

    if (websocketRef.current) {
      websocketRef.current.close();
      websocketRef.current = null;
    }

    setIsRecording(false);
    statusRef.current = "idle";
  };

  // Cleanup Effect for Component Unmount
  useEffect(() => {
    return () => stopRecording();
  }, []);


  return (
    <div className="min-h-screen bg-gray-50 flex">
      {/* Main content area (75% width) */}
      <Container maxWidth="lg" sx={{ py: 4 }}>
        <Paper elevation={0} sx={{ p: 4, backgroundColor: 'background.default' }}>
          {/* Header */}
          <Box sx={{ textAlign: 'center', mb: 4 }}>
            <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', mb: 2 }}>
              <HeadphonesIcon sx={{ fontSize: 40, color: 'primary.main', mr: 1 }} />
              <Typography variant="h1" component="h1" color="primary.main">
                AI Audio Transcription
              </Typography>
            </Box>
            <Typography variant="h6" color="text.secondary">
              Real-time speech-to-text transcription and audio file processing
            </Typography>
          </Box>

          {/* Connection Error Alert */}
          {connectionError && (
            <Alert severity="error" sx={{ mb: 3 }} onClose={() => setConnectionError(null)}>
              {connectionError}
            </Alert>
          )}

          {/* Audio Recorder Section */}
          <Box sx={{ mb: 4 }}>
            <AudioRecorder
              isRecording={isRecording}
              onStartRecording={startRecording}
              onStopRecording={stopRecording}
            />
          </Box>

          {/* Transcriptions Display */}
          <Box sx={{ mb: 4 }}>
            <TranscriptionList transcriptions={transcriptions} />
          </Box>


        </Paper>

      </Container>

      {/* Assistant Panel (25% width) */}
      <div className="w-1/4 bg-white border-l border-gray-200 shadow-xl flex flex-col h-screen">
        {/* Section 1: Customer Profile - Fixed height */}
        <div className="h-40 border-b border-gray-200">
          <CustomerProfile />
        </div>

        {/* Section 2: Previous Calls Recommendations - Expandable */}
        <div className="border-b border-gray-200">
          <PreviousCallsRecommendations />
        </div>

        {/* Section 3: Real-time Mood Detection - Smaller height */}
        <div className="h-20 border-b border-gray-200">
          <MoodDetection />
        </div>

        {/* Section 4: Question Assistant - Expandable */}
        <div className="border-b border-gray-200">
          <QuestionAssistant />
        </div>

        {/* Section 5: Live Talk Suggestions - Remaining space */}
        <div className="flex-1 min-h-0">
          <LiveTalkSuggestions />
        </div>
      </div>
    </div>
  );
};

export default Index;
